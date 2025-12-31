using ELP_BussinessLogic.Configuration;
using ELP_BussinessLogic.Utility;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Options;
using System.IO.Compression;

namespace ELP_BussinessLogic.IService.Service
{
    public class GCSService : IGCSService
    {
        //Đối tượng dùng để lấy những config của GCS
        private readonly GCSConfiguration _options;
        //Đối tượng dùng để chưa thông tin xác thực của google
        private readonly GoogleCredential _googleCredential;
        public GCSService(IOptions<GCSConfiguration> options)
        {
            _options = options.Value;
            try
            {
                //Kiểm tra môi trường chạy
                var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                if (environment == "Production")
                {
                    _googleCredential = GoogleCredential.FromJson(_options.GCPStorageAuthFile);
                }
                else
                {
                    _googleCredential = GoogleCredential.FromFile(_options.GCPStorageAuthFile);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //Xóa File và folder tương ứng trên GCS
        public async Task DeleteFileAsync(string fileNameToDelete, PlanType plan)
        {
            try
            {
                //tạo đối tượng StorageClient để tương tác với GCS
                using (var storageClient = StorageClient.Create(_googleCredential))
                {
                    if (plan == PlanType.Lesson)
                    {
                        //Kiểm tra xem có tồn tại Object trong bucket không
                        if (ObjectExistsAsync(storageClient, _options.LessonPlanBucket, fileNameToDelete))
                        {
                            //Xóa đối tượng trong bucket chứa file zip
                            await storageClient.DeleteObjectAsync(_options.LessonPlanBucket, fileNameToDelete);

                            if (ObjectExistsAsync(storageClient, _options.ScormStaticSiteBucket, Path.GetFileNameWithoutExtension(fileNameToDelete) + "/"))
                            {
                                //Xóa folder trong bucket chứa folder static site
                                await DeleteFolderContents(storageClient, _options.ScormStaticSiteBucket, Path.GetFileNameWithoutExtension(fileNameToDelete) + "/");
                            }
                        }
                    }
                    if (plan == PlanType.Department)
                    {
                        if (ObjectExistsAsync(storageClient, _options.DepartmentPlanBucket, fileNameToDelete))
                        {
                            await storageClient.DeleteObjectAsync(_options.DepartmentPlanBucket, fileNameToDelete);
                        }
                    }
                    if (plan == PlanType.Subject)
                    {
                        if (ObjectExistsAsync(storageClient, _options.SubjectPlanBucket, fileNameToDelete))
                        {
                            await storageClient.DeleteObjectAsync(_options.SubjectPlanBucket, fileNameToDelete);
                        }
                    }
                    if (plan == PlanType.Sample)
                    {
                        if (ObjectExistsAsync(storageClient, "sampleappendix", fileNameToDelete))
                        {
                            await storageClient.DeleteObjectAsync("sampleappendix", fileNameToDelete);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private bool ObjectExistsAsync(StorageClient storageClient, string? bucketName, string objectName)
        {
            try
            {
                var objects = storageClient.ListObjects(bucketName);
                return objects.Any(obj => obj.Name.Contains(objectName));
            }
            catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return false; // Đối tượng không tồn tại
            }
        }

        // đệ quy xóa folder cùng các file và subfolder
        private static async Task DeleteFolderContents(StorageClient storageClient, string? bucketName, string folderName)
        {
            // Liệt kê tất cả đối tượng trong thư mục
            var objects = storageClient.ListObjectsAsync(bucketName, folderName);

            // Xóa từng đối tượng trong thư mục
            await foreach (var obj in objects)
            {
                // Nếu là thư mục con, thực hiện đệ quy để xóa nội dung bên trong trước
                if (obj.Name.EndsWith("/"))
                {
                    await DeleteFolderContents(storageClient, bucketName, obj.Name);
                }

                // Xóa đối tượng
                await storageClient.DeleteObjectAsync(bucketName, obj.Name);
            }
        }

        //Lấy Signed URL của 1 file trên GCS
        public async Task<string> GetSignedUrlAsync(string fileNameToRead, int TypeId, int timeOutInMinutes = 120)
        {
            try
            {
                //lấy ServiceAccountCredential từ _googleCredential
                var sac = _googleCredential.UnderlyingCredential as ServiceAccountCredential;
                //Tạo một đối tượng UrlSigner từ ServiceAccountCredential để tạo signed URL.
                var urlSigner = UrlSigner.FromCredential(sac);
                string? bucketname;
                if (TypeId == 1 || TypeId == 2)
                {
                    bucketname = _options.DepartmentPlanBucket;
                }
                else if (TypeId == 3)
                {
                    bucketname = _options.SubjectPlanBucket;
                }
                else if (TypeId == 4)
                {
                    bucketname = _options.LessonPlanBucket;
                }
                else if (TypeId == 6)
                {
                    bucketname = _options.ZipLessonPlanBucket;
                }
                else
                {
                    return string.Empty;
                }
                //Tạo signed URL
                var signedUrl = await urlSigner.SignAsync(bucketname, fileNameToRead, TimeSpan.FromMinutes(timeOutInMinutes));
                return signedUrl.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<(string, string)>> GetSignedUrlSampleAppendixAsync(int timeOutInMinutes = 30)
        {
            try
            {
                //lấy ServiceAccountCredential từ _googleCredential
                var sac = _googleCredential.UnderlyingCredential as ServiceAccountCredential;
                //Tạo một đối tượng UrlSigner từ ServiceAccountCredential để tạo signed URL.
                var urlSigner = UrlSigner.FromCredential(sac);
                string? bucketname = "sampleappendix";
                List<(string, string)> list = new List<(string, string)>();
                var signedUrlTasks = new List<Task<(string, string)>>();
                using (var storageClient = StorageClient.Create(_googleCredential))
                {
                    var objects = storageClient.ListObjects(bucketname);
                    foreach (var item in objects.OrderByDescending(c => c.TimeCreatedDateTimeOffset).ToList())
                    {
                        //Tạo signed URL
                        var signedUrl = await urlSigner.SignAsync(bucketname, item.Name, TimeSpan.FromMinutes(timeOutInMinutes));
                        list.Add((item.Name, signedUrl.ToString()));
                    }
                }

                return list;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //Upload file lên GCS
        public async Task<string> UploadFileAsync(MemoryStream fileToUpload, string fileContentType, string fileNameToSave, int TypeId)
        {
            try
            {
                //tạo đối tượng StorageClient để tương tác với GCS
                using (var storageClient = StorageClient.Create(_googleCredential))
                {
                    string? bucketname;
                    if (TypeId == 1 || TypeId == 2)
                    {
                        bucketname = _options.DepartmentPlanBucket;
                    }
                    else if (TypeId == 3)
                    {
                        bucketname = _options.SubjectPlanBucket;
                    }
                    else if (TypeId == 4)
                    {
                        bucketname = _options.LessonPlanBucket;
                    }
                    else if (TypeId == 8)
                    {
                        bucketname = "sampleappendix";
                    }
                    else
                    {
                        throw new Exception("TypeId Invalid!!");
                    }

                    //upload File lên GCS bucket
                    var uploadedFile = await storageClient.UploadObjectAsync(bucketname, fileNameToSave, fileContentType, fileToUpload);
                    //trả về MediaLink của file
                    return uploadedFile.MediaLink;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        //Đọc file zip và giải nén, sau đó upload lên GCS
        public async Task<string> UploadUnZipFolderToGcs(MemoryStream zipPackage, string FileName)
        {
            try
            {
                //lấy file name để tạo rootFolder
                string rootFolderName = Path.GetFileNameWithoutExtension(FileName);
                string link;
                using (var storageClient = StorageClient.Create(_googleCredential))
                {
                    using (MemoryStream file = new MemoryStream())
                    using (MemoryStream zipMemoryStream = new MemoryStream())
                    {
                        //đọc stream của file và đặt con trỏ về đầu stream
                        await zipPackage.CopyToAsync(file);
                        zipPackage.Position = 0;

                        //đọc stream của file và đặt con trỏ về đầu stream
                        await zipPackage.CopyToAsync(zipMemoryStream);
                        zipMemoryStream.Position = 0;
                        //đọc những Archive trong file
                        await NewMethod(rootFolderName, storageClient, zipMemoryStream);
                        var File = await storageClient.UploadObjectAsync(_options.LessonPlanBucket, rootFolderName + ".zip", "application/x-zip-compressed", file);
                        link = File.MediaLink;
                    }
                }
                return link;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private async Task NewMethod(string rootFolderName, StorageClient storageClient, MemoryStream zipMemoryStream)
        {
            using (ZipArchive zipArchive = new ZipArchive(zipMemoryStream, ZipArchiveMode.Read))
            {
                //lặp qua những Archive vừa đọc
                foreach (ZipArchiveEntry entry in zipArchive.Entries)
                {
                    //mở entry từ zipArchive
                    //CourseTeamplate/common/entry.xyz

                    if (IsCodeFileExtension(entry.Name))
                    {
                        throw new Exception("File Invalid");
                    }
                    using (Stream entryStream = entry.Open())
                    {
                        using (MemoryStream entryMemoryStream = new MemoryStream())
                        {
                            //đọc stream trong entry và đưa con trỏ về 0
                            await entryStream.CopyToAsync(entryMemoryStream);
                            entryMemoryStream.Position = 0;
                            //tạo đối tượng StorageClient để tương tác với GCS

                            //tạo 1 Object trong GCS bucket
                            var storageObject = new Google.Apis.Storage.v1.Data.Object
                            {
                                Bucket = _options.ScormStaticSiteBucket,
                                Name = rootFolderName + "/" + entry.FullName,
                                ContentType = Utility.Util.GetMimeType(entry.FullName),
                                ContentDisposition = "inline",
                            };
                            //upload Object lên GCS bucket
                            var uploadedFile = await storageClient.UploadObjectAsync(storageObject, entryMemoryStream);
                        }
                    }
                }
            }
        }

        private static bool IsCodeFileExtension(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return false;
            }

            var extension = Path.GetExtension(fileName).ToLower();
            var codeExtensions = new string[] {
                ".java", ".cs", ".c", ".cpp", ".php", ".py",
                ".go", ".rb", ".swift", ".kotlin", ".perl", ".bash",
                ".sql", ".h", ".hpp", ".m", ".mm",".asm",".pas",".vb",".lua",".R",".scala",".hs",".erlang",".elixir",".clj"
            };
            return codeExtensions.Contains(extension);
        }
        //Lấy public URL của static site
        public string? GetFilePublicURLInFolder(string folderName)
        {
            try
            {
                //tạo đối tượng StorageClient để tương tác với GCS
                using (var storageClient = StorageClient.Create(_googleCredential))
                {
                    //Tìm 1 đối tượng có tên là index trong folder(chỉ có 1 đối tượng duy nhất)
                    var objects = storageClient.ListObjects(_options.ScormStaticSiteBucket, folderName)
                    .FirstOrDefault(x => x.Name.Contains("index"));
                    if (objects != null)
                    {
                        //trả về public URL của site
                        return $"https://storage.googleapis.com/{_options.ScormStaticSiteBucket}/{objects.Name}?";
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}