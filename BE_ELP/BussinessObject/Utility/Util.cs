using System.Security.Cryptography;
using System.Text;

namespace ELP_BussinessLogic.Utility
{
    public class Util
    {
        public static string GetMimeType(string fileName)
        {
            Dictionary<string, string> mimeTypeMappings = new Dictionary<string, string>
        {
            { ".html", "text/html" },
            { ".htm", "text/html" },
            { ".css", "text/css" },
            { ".js", "application/javascript" },
            { ".json", "application/json" },
            { ".xml", "application/xml" },
            { ".xsd", "application/xml" },
            { ".dtd", "application/xml-dtd" },
            { ".txt", "text/plain" },
            { ".pdf", "application/pdf" },
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            { ".gif", "image/gif" },
            { ".bmp", "image/bmp" },
            { ".ico", "image/x-icon" },
            { ".svg", "image/svg+xml" },
            { ".mp3", "audio/mpeg" },
            { ".mp4", "video/mp4" },
            { ".avi", "video/x-msvideo" },
            { ".woff", "application/font-woff" },
            { ".woff2", "application/font-woff2" },
            { ".ttf", "application/font-sfnt" },
            { ".otf", "application/font-sfnt" },
            { ".eot", "application/vnd.ms-fontobject" },
            { ".xls", "application/vnd.ms-excel" },
            { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
            { ".doc", "application/msword" },
            { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        };

            string fileExtension = System.IO.Path.GetExtension(fileName)?.ToLowerInvariant() ?? string.Empty;

            if (mimeTypeMappings.TryGetValue(fileExtension, out string mimeType))
            {
                return mimeType;
            }

            return "application/octet-stream";
        }

        public static string GenerateSaveFileName(int UserId, int EntityId, int TypeId)
        {
            if (TypeId == 2)
            {
                return $"User__{UserId}__Department__{EntityId}__Type_{TypeId}";
            }
            else if (TypeId == 3)
            {
                return $"User__{UserId}__Subject__{EntityId}__Type_{TypeId}";
            }
            else if (TypeId == 4)
            {
                return $"User_{UserId}__Lesson__{EntityId}__Type_{TypeId}";
            }
            else if (TypeId == 17)
            {
                return $"User_{UserId}__Lesson__{EntityId}__Type_{TypeId}__{GenerateRandomString(5)}";
            }
            throw new Exception("TypeId invalid");
        }

        public static string GenerateSaveFileName(int UserId, int DepartmentId, int SubjectId, int TypeId)
        {
            return $"User_{UserId}__Depart__{DepartmentId}__Subject__{SubjectId}__Type_{TypeId}";
        }

        public static string GenerateRandomString(int length)
        {
            // Chuỗi chứa tất cả các ký tự được cho
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder stringBuilder = new StringBuilder();

            // Sử dụng thời gian hiện tại để tạo seed cho bộ sinh số ngẫu nhiên
            Random random = new Random(DateTime.Now.ToLocalTime().Millisecond);

            // Lặp qua độ dài mong muốn của chuỗi
            for (int i = 0; i < length; i++)
            {
                // Chọn một ký tự ngẫu nhiên từ chuỗi chars và thêm vào stringBuilder
                stringBuilder.Append(chars[random.Next(chars.Length)]);
            }

            // Trả về chuỗi kết quả
            return stringBuilder.ToString();
        }

        public static string Encrypt(string plainText, string key)
        {
            byte[] iv = new byte[16]; // Initialization vector
            byte[] encrypted;
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = iv;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }
            return Convert.ToBase64String(encrypted);
        }

        public static string Decrypt(string cipherText, string key)
        {
            byte[] iv = new byte[16]; // Initialization vector
            byte[] cipherTextBytes = Convert.FromBase64String(cipherText);
            string plaintext;
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(cipherTextBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
            return plaintext;
        }

        public static string ComputeSha256Hash(string plainText)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Chuyển đổi chuỗi thành mảng byte
                byte[] bytes = Encoding.UTF8.GetBytes(plainText);

                // Mã hóa mảng byte bằng SHA-256
                byte[] hashBytes = sha256.ComputeHash(bytes);

                // Chuyển đổi mảng byte đã mã hóa thành chuỗi hex
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    builder.Append(hashBytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
    }
}