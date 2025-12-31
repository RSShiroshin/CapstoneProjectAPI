using ELP_DataAccess.Models;

namespace ELP_DataAccess.DAO
{
    public class SemesterDAO
    {
        public SchoolYear? checkDuplicateSemester(DateTime startTime, DateTime endTime, int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.SchoolYears
                        .FirstOrDefault(o => o.SchoolId == schoolId
                        && (
                            (o.StartTime.Date <= startTime.Date && o.EndTime.Date >= startTime)
                            || (o.StartTime.Date <= endTime.Date && o.EndTime.Date >= endTime)
                            || (o.StartTime.Date >= startTime.Date && o.EndTime.Date <= endTime)
                            || (o.StartTime.Date <= startTime.Date && o.EndTime.Date >= endTime)
                        ));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<SchoolYear> GetListSemesterOfSchool(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.SchoolYears
                        .Where(o => o.SchoolId == id)
                        .OrderByDescending(o => o.StartTime)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public SchoolYear? GetSemesterById(int semesterId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.SchoolYears
                        .FirstOrDefault(o => o.Id == semesterId);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CreateSemester(SchoolYear semester)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.SchoolYears.Add(semester);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public SchoolYear? GetNearestSemester(DateTime now, int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var semester = context.SchoolYears.FirstOrDefault(o => o.SchoolId == schoolId && (o.StartTime <= now && o.EndTime >= now));
                    if (semester == null)
                    {
                        semester = context.SchoolYears
                            .Where(o => o.SchoolId == schoolId && o.EndTime < now).OrderByDescending(o => o.EndTime).FirstOrDefault();
                    }
                    return semester;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteSemester(int semesterId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var semester = context.SchoolYears.FirstOrDefault(o => o.Id == semesterId);
                    if (semester != null)
                    {
                        context.SchoolYears.Remove(semester);
                    }
                    else
                    {
                        throw new Exception("Can't found SchoolYear");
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