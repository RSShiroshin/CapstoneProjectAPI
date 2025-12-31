using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class DepartmentDAO
    {
        public Department? GetDepartmentById(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Departments.Include(o => o.HeadOfDepartment)
                        .FirstOrDefault(o => o.Id == id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Department? GetDepartmentByName(string departmentName)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Departments
                        .FirstOrDefault(o => o.DepartmentName.Equals(departmentName) && o.IsDisabled == false);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Department? GetDepartmentByNameIncludeDisable(string departmentName)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Departments
                        .FirstOrDefault(o => o.DepartmentName.Equals(departmentName));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Department> GetListDepartmentBySchoolId(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Departments
                        .Include(o => o.HeadOfDepartment)
                        .Where(o => o.SchoolId == id && o.IsDisabled == false)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Department? GetDepartmentByHodId(int headOfDepartmentId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Departments.Include(o => o.HeadOfDepartment).FirstOrDefault(o => o.HeadOfDepartmentId == headOfDepartmentId && o.IsDisabled == false);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Department? GetOtherDepartmentByHodId(int headOfDepartmentId, int departmentId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Departments
                        .Include(o => o.HeadOfDepartment)
                        .FirstOrDefault(o => o.HeadOfDepartmentId == headOfDepartmentId && o.Id != departmentId && o.IsDisabled == false);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string GetHeadOfDepartmentNameByUserId(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    string headOfDepartmentName = context.Users.FirstOrDefault(o => o.Id == id).Fullname;
                    return headOfDepartmentName;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<string> GetDepartmentSubjectNames(int departmentId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<string> departmentSubjects = context.Subjects
                        .Where(o => o.DepartmentId == departmentId)
                        .Select(o => o.SubjectName)
                        .Distinct()
                        .ToList();
                    return departmentSubjects;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Subject> GetSubjectsByDepartmentId(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Subjects.Where(o => o.DepartmentId == id && o.IsDisabled == false).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Subject> GetSubjectsByDepartmentIdGroupByName(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Subjects
                        .Where(o => o.DepartmentId == id && o.IsDisabled == false)
                        .GroupBy(o => o.SubjectName.ToLower().Trim())
                        .Select(o => o.First())
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<User> GetTeacherOfDepartment(int departmentId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Subject> subjectsInDepartment = GetSubjectsByDepartmentId(departmentId);
                    List<User> teachersInDepartment = context.SubjectTeacherDetails
                        .Include(o => o.Teacher)
                        .AsEnumerable()  // Chuyển đổi thành IEnumerable ở đây
                        .Where(detail => subjectsInDepartment.Any(s => s.Id == detail.SubjectId) && detail.Teacher.DeleteAt == null)
                        .Select(detail => detail.Teacher)
                        .Distinct()
                        .ToList();
                    return teachersInDepartment;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CreateDepartment(Department o)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    o.CreateAt = DateTime.Now.ToLocalTime();
                    o.IsDisabled = false;
                    context.Departments.Add(o);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateDepartment(Department o)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(o).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteDepartment(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var department = GetDepartmentById(id);
                    if (department != null)
                    {
                        department.IsDisabled = true;
                        context.Entry(department).State = EntityState.Modified;
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}