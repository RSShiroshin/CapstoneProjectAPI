using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class TeachingInformationDAO
    {
        public void AddTeachingInformation(TeachingInformation teachingInformation)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.TeachingInformation.Add(teachingInformation);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateTeachingInformation(TeachingInformation teachingInformation)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(teachingInformation).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public TeachingInformation? FindTeachingInformation(int classId, int semesterId, int? subjectId, int? teacherId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.TeachingInformation
                        .FirstOrDefault(o => o.ClassId == classId
                        && o.SchoolYearId == semesterId
                        && o.SubjectId == subjectId
                        && o.TeacherId == teacherId);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<User> GetListTeacherTeachingBySubject(int subjectId, int semesterId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.TeachingInformation
                        .Include(o => o.Teacher)
                        .Include(o => o.Subject)
                        .Include(o => o.SchoolYear)
                        .Include(o => o.Class)
                        .Where(o => o.SubjectId == subjectId && o.SchoolYearId == semesterId)
                        .GroupBy(o => o.TeacherId)
                        .Select(o => o.FirstOrDefault().Teacher)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<TeachingInformation> GetListTeachingInforInSemester(int semesterId)
        {
            using (var context = new ElpCapstoneContext())
            {
                return context.TeachingInformation
                    .Include(o => o.Teacher)
                    .Include(o => o.Subject)
                    .Include(o => o.SchoolYear)
                    .Include(o => o.Class)
                    .Where(o => o.SchoolYearId == semesterId)
                    .ToList();
            }
        }

        public object GetListTeacherTeachingByCLassId(int classId, int semesterId)
        {
            using (var context = new ElpCapstoneContext())
            {
                return context.TeachingInformation
                    .Include(o => o.Teacher)
                    .Include(o => o.Subject)
                    .Include(o => o.SchoolYear)
                    .Include(o => o.Class)
                    .Where(o => o.ClassId == classId && o.SchoolYearId == semesterId)
                    .GroupBy(o => o.TeacherId)
                    .Select(o => o.FirstOrDefault().Teacher)
                    .ToList();
            }
        }

        public List<TeachingInformation?> GetListTeachingInforOfClassInSemester(int classId, int semesterId, DateTime weekStartDate, DateTime weekEndDate)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.TeachingInformation
                        .Include(o => o.Teacher)
                        .Include(o => o.Subject)
                        .Include(o => o.SchoolYear)
                        .Include(o => o.Class)
                        .GroupJoin(context.Sessions.Where(s => s.SessionDate >= weekStartDate && s.SessionDate <= weekEndDate),
                                   teachingInfo => teachingInfo.Id,
                                   session => session.TeachingInformationId,
                                   (teachingInfo, sessions) => new { TeachingInformation = teachingInfo, Sessions = sessions })
                        .SelectMany(g => g.Sessions.DefaultIfEmpty(), (g, session) => new { g.TeachingInformation, Session = session })
                        .Where(o => o.TeachingInformation.ClassId == classId && o.TeachingInformation.SchoolYearId == semesterId)
                        .GroupBy(o => o.TeachingInformation.SubjectId)
                        .Select(g => g.OrderByDescending(o => o.Session != null ? 1 : 0).FirstOrDefault().TeachingInformation)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Session> GetSessionsFromDateByTeachingInforIds(List<int> teachingInformations, DateTime weekStartDate)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Sessions
                        .Where(o => teachingInformations
                        .Contains((int)o.TeachingInformationId) && o.SessionDate >= weekStartDate)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public TeachingInformation? GetTeachingInforById(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.TeachingInformation
                        .FirstOrDefault(o => o.Id == id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<int> GetTeachingInforIdBySemesterClassSubject(int semesterId, int classId, int subjectId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.TeachingInformation
                        .Include(o => o.Teacher)
                        .Include(o => o.Subject)
                        .Include(o => o.SchoolYear)
                        .Include(o => o.Class)
                        .Where(o => o.SubjectId == subjectId && o.SchoolYearId == semesterId && o.ClassId == classId)
                        .Select(o => o.Id)
                        .ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteListTeachingInfor(List<int> teachingInforIds)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    foreach (var id in teachingInforIds)
                    {
                        TeachingInformation teachingInformation = GetTeachingInforById(id);
                        context.TeachingInformation.Remove(teachingInformation);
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