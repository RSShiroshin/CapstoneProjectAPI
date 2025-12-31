using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ELP_DataAccess.DAO
{
    public class UserDAO
    {
        public User? GetUserById(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Users/*.Include(x=>x.DepartmentPlans)
                        .Include(x => x.SubjectPlans)
                        .Include(x => x.DepartmentSubjectPlans)
                        .Include(x => x.LessonPlans)*/
                        .FirstOrDefault(o => o.Id == id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<User> GetAllUserInSystem()
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Users.Where(o => o.DeleteAt == null).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public User? GetUserLogin(string email, string password)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Users.FirstOrDefault(o => o.Email.Equals(email) && o.Password.Equals(password));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public User? GetUserByGmail(string gmail)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Users.FirstOrDefault(o => o.Gmail.Equals(gmail));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public User? GetUserByRefershToken(string token)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Users.FirstOrDefault(o => o.RefreshToken.Equals(token));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public User? GetUserByEmail(string email)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Users.FirstOrDefault(x => x.Email.Equals(email));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool IsGmailExist(string gmail)
        {
            try
            {
                return GetUserByGmail(gmail) != null ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public List<User> GetTeachersBySchoolId(int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    RoleDAO roleDAO = new RoleDAO();
                    var tmp = context.Users.Where(o => o.SchoolId == schoolId && o.DeleteAt == null).OrderBy(o => o.Fullname).ToList();
                    var teacher = new List<User>();
                    foreach (var t in tmp)
                    {
                        if (roleDAO.GetRoleByUserId(t.Id).Any(x => x.Id == 3))
                        {
                            teacher.Add(t);
                        }
                    }
                    return teacher;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<User> GetNotHomeRoomTeachersOfSchoolToSelect(int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<int> homeroomTeacherIds = context.Classes
                        .Where(o => o.SchoolId == schoolId && o.HomeroomTeacherId != 0)
                        .Select(o => o.HomeroomTeacherId)
                        .ToList();
                    List<User> teachers = context.Users.Where(o => o.SchoolId == schoolId
                        && !homeroomTeacherIds.Contains(o.Id)
                        && o.DeleteAt == null).OrderBy(o => o.Fullname).ToList();
                    return teachers;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void UpdatePasswordUser(int id, string password)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var tmp = GetUserById(id);
                    tmp.Password = password;
                    context.Entry(tmp).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception) { throw; }
        }
        public int TotalTeacher(int SchoolId)
        {
            int count = 0;
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var quantity = from School in context.Schools
                                   where School.Id == SchoolId
                                   join user in context.Users on School.Id equals user.SchoolId
                                   join userRole in context.UserRoles on user.Id equals userRole.UserId
                                   where userRole.RoleId == 3
                                   select user;
                    count = quantity.Count();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return count;
        }

        public int SavePrincipal(User principal)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    if (GetUserByEmail(principal.Email) != null)
                    {
                        throw new Exception("Email Existed!!");
                    }
                    principal.CreateAt = DateTime.Now.ToLocalTime();
                    principal.Password = ComputeSha256Hash("12345678");
                    principal.RefreshToken = GenerateRefreshToken();
                    context.Users.Add(principal);
                    context.SaveChanges();
                    int newUserId = principal.Id;
                    return newUserId;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString());
            }
        }

        public int UpdatePrincipal(User principal)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var result = context.Users.FirstOrDefault(x => x.Id == principal.Id);
                    if (result != null)
                    {
                        // Update the properties of the existing entity with the values from the school parameter
                        result.Fullname = principal.Fullname;
                        result.Dob = principal.Dob;
                        result.Gender = principal.Gender;
                        result.Email = principal.Email;
                        result.PhoneNumber = principal.PhoneNumber;
                        result.AcademicLevel = principal.AcademicLevel;
                        result.UpdateAt = DateTime.Now.ToLocalTime(); ;
                        result.CreateAt = result.CreateAt;
                        context.SaveChanges();
                        return result.Id;
                    }
                    else
                    {
                        return -1;
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        private static string ComputeSha256Hash(string plainText)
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
        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
        public List<SubjectTeacherDetail> GetTeachersBySubjectId(int subjectId, int schoolId)
        {
            try
            {
                var listTeachers = new List<SubjectTeacherDetail>();
                using (var context = new ElpCapstoneContext())
                {
                    listTeachers = context.SubjectTeacherDetails
                        .Include(x => x.Teacher)
                        .Where(o => o.SubjectId == subjectId && o.Teacher.SchoolId == schoolId && o.Teacher.DeleteAt == null)
                        .ToList();
                    return listTeachers;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<User> GetTeachersCanTeachSubject(int subjectId)
        {
            try
            {
                var listTeachers = new List<User>();
                using (var context = new ElpCapstoneContext())
                {
                    listTeachers = context.SubjectTeacherDetails
                        .Include(o => o.Teacher)
                        .Where(o => o.SubjectId == subjectId && o.Teacher.DeleteAt == null)
                        .Select(o => o.Teacher)
                        .OrderBy(o => o.Fullname)
                        .ToList();
                    return listTeachers;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public User? GetPrincipalOfSchool(int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var usersInSchoolWithRole = from user in context.Users
                                                where user.SchoolId == schoolId
                                                join userRole in context.UserRoles on user.Id equals userRole.UserId
                                                where userRole.RoleId == 1
                                                select user;
                    return usersInSchoolWithRole.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public int AddTeacher(User teacher, int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    if (GetUserByEmail(teacher.Email) != null)
                    {
                        throw new Exception("Email Existed!!");
                    }

                    teacher.Id = 0;
                    teacher.CreateAt = DateTime.Now.ToLocalTime();
                    teacher.Password = ComputeSha256Hash("12345678");
                    teacher.SchoolId = schoolId;
                    teacher.RefreshToken = GenerateRefreshToken();
                    context.Users.Add(teacher);
                    context.SaveChanges();
                    return teacher.Id;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void UpdateGmailUser(User user)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    user.UpdateAt = DateTime.Now.ToLocalTime();
                    context.Entry(user).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void UpdateTeacher(User teacher)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var tmp = GetUserById(teacher.Id);
                    if (tmp == null)
                    {
                        throw new Exception("Not Found TeacherId" + teacher.Id);
                    }
                    tmp.Gender = teacher.Gender;
                    tmp.Fullname = teacher.Fullname;
                    tmp.Address = teacher.Address;
                    tmp.RefreshToken = teacher.RefreshToken;
                    tmp.Dob = teacher.Dob;
                    tmp.Gmail = teacher.Gmail;
                    tmp.UpdateAt = DateTime.Now.ToLocalTime();
                    tmp.DeleteAt = teacher.DeleteAt;
                    tmp.AcademicLevel = teacher.AcademicLevel;
                    tmp.SchoolId = teacher.SchoolId;
                    context.Entry(tmp).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DeleteTeacher(int teacherId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var tmp = GetUserById(teacherId);
                    if (tmp == null)
                    {
                        throw new Exception("Not Found TeacherId" + teacherId);
                    }
                    tmp.DeleteAt = DateTime.Now.ToLocalTime();
                    context.Entry(tmp).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}