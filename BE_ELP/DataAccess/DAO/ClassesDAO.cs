using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class ClassesDAO
    {
        public Class? GetClassById(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Classes
                        .FirstOrDefault(o => o.Id == id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Class? GetClassByName(string className, int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Classes
                        .FirstOrDefault(o => o.ClassName.Trim().ToLower() == className.Trim().ToLower()
                        && o.SchoolId == schoolId);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Class> GetListClassesBySchoolId(int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Classes
                        .Where(o => o.SchoolId == schoolId).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Class> GetListClassesBySchoolIdAndGrade(int schoolId, int grade)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Classes.Include(o => o.HomeroomTeacher)
                        .Where(o => o.SchoolId == schoolId && o.Grade == grade).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CreateClass(Class classes)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Classes.Add(classes);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateClass(Class @class)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(@class).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteClass(int classId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var classes = context.Classes.FirstOrDefault(o => o.Id == classId);
                    if (classes != null)
                    {
                        context.Classes.Remove(classes);
                    }
                    else
                    {
                        throw new Exception("Can't found class");
                    }

                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}