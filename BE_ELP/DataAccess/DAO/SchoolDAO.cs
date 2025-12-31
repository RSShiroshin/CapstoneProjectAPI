using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class SchoolDAO
    {
        public List<School> GetSchools()
        {
            var list = new List<School>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    list = context.Schools
                        .Include(x => x.ProvinceCodeNavigation)
                        .Where(x => x.DeleteAt == null)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }

        public List<School> GetListDeletedSchool()
        {
            var list = new List<School>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    list = context.Schools
                        .Include(x => x.ProvinceCodeNavigation)
                        .Where(x => x.DeleteAt != null)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }

        public School? GetSchool(int? id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Schools
                        .Include(x => x.ProvinceCodeNavigation)
                        .Include(x => x.DistrictCodeNavigation)
                        //.Where(x => x.DeleteAt == null)
                        .FirstOrDefault(a => a.Id == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public int SaveSchool(School school)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    bool isDuplicate = context.Schools.Any(x => x.SchoolName.ToLower().Equals(school.SchoolName.ToLower())
                    && x.ProvinceCode.Equals(school.ProvinceCode));
                    if (isDuplicate)
                    {
                        return -1;
                    }
                    DateTime d = DateTime.Now.ToLocalTime();
                    school.CreateAt = d;
                    context.Schools.Add(school);
                    context.SaveChanges();
                    int newSchoolId = school.Id;
                    return newSchoolId;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString());
            }
        }

        public int UpdateSchool(School school)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var result = context.Schools.FirstOrDefault(x => x.Id == school.Id);
                    if (result != null)
                    {
                        // Update the properties of the existing entity with the values from the school parameter
                        DateTime d = DateTime.Now.ToLocalTime();
                        result.SchoolName = school.SchoolName;
                        result.SchoolLevel = school.SchoolLevel;
                        result.ProvinceCode = school.ProvinceCode;
                        result.DistrictCode = school.DistrictCode;
                        result.DetailAddress = school.DetailAddress;
                        result.UpdateAt = d;
                        result.CreateAt = result.CreateAt;

                        //     bool isDuplicate = context.Schools.Any(x => x.SchoolName.ToLower().Equals(result.SchoolName.ToLower())
                        //&& x.ProvinceCode.Equals(result.ProvinceCode));
                        //     if (isDuplicate)
                        //     {
                        //         return -1;
                        //     }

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

        public void DeleteSchool(School school)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.Schools.SingleOrDefault(x => x.Id == school.Id);
                    if (p1 == null)
                    {
                        throw new Exception("Not Found");
                    }
                    p1.DeleteAt = DateTime.Now.ToLocalTime();
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public int GetTotalSchool()
        {
            int count = 0;
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    count = context.Schools.Where(x => x.DeleteAt == null).Count();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return count;
        }

        public int GetTotalSchool(string key)
        {
            int count = 0;
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    count = context.Schools.Where(x => x.DeleteAt == null && x.SchoolName.ToLower().Contains(key.ToLower())).Count();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return count;
        }

        public List<School> GetSchoolsByPaging(int page, int pageSize)
        {
            List<School> p = new List<School>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var totalCount = context.Schools
                        .Where(x => x.DeleteAt == null)
                        .Count();
                    var totalPages = (int)Math.Ceiling((decimal)totalCount / pageSize);
                    p = context.Schools
                        .Where(x => x.DeleteAt == null)
                        .Include(x => x.ProvinceCodeNavigation)
                        .OrderBy(p => p.SchoolName)
                        .ThenBy(p => p.ProvinceCodeNavigation.ProvinceName)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return p;
        }

        public List<School> GetSchoolsByPaging(int page, int pageSize, string key)
        {
            List<School> p = new List<School>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var totalCount = context.Schools
                        .Where(x => x.DeleteAt == null && x.SchoolName.ToLower().Contains(key.ToLower()))
                        .Count();
                    var totalPages = (int)Math.Ceiling((decimal)totalCount / pageSize);
                    p = context.Schools
                        .Where(x => x.DeleteAt == null && x.SchoolName.ToLower().Contains(key.ToLower()))
                        .Include(x => x.ProvinceCodeNavigation)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .OrderBy(x => x.CreateAt)
                        .ToList();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return p;
        }

        public void UnlockSchool(School school)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.Schools.SingleOrDefault(x => x.Id == school.Id);
                    if (p1 == null)
                    {
                        throw new Exception("Not Found");
                    }
                    p1.DeleteAt = null;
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