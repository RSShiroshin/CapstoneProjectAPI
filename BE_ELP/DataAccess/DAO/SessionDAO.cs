using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class SessionDAO
    {
        public Session? GetSessionById(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    Session session = context.Sessions.Include(o => o.Repeat).FirstOrDefault(s => s.Id == id);
                    return session;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Session> GetSessionsOfClassByDate(int classId, DateTime sessionDate)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Session> list = context.Sessions
                        .Include(o => o.TeachingInformation.Subject)
                        .Include(o => o.TeachingInformation.Teacher)
                        .Include(o => o.Repeat)
                        .Where(o => o.TeachingInformation.ClassId == classId && o.SessionDate.Date == sessionDate.Date)
                        .OrderBy(o => o.SessionNumber)
                        .ToList();
                    return list;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Session> GetSessionsOfClassFromDate(int classId, DateTime now)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Session> list = context.Sessions
                        .Include(o => o.TeachingInformation.Subject)
                        .Include(o => o.TeachingInformation.Teacher)
                        .Include(o => o.Repeat)
                        .Where(o => o.TeachingInformation.ClassId == classId && o.SessionDate.Date >= now.Date)
                        .OrderBy(o => o.SessionNumber)
                        .ToList();
                    return list;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Session> GetSessionsHaveSameRepeat(Session baseSession)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Session> sessions = context.Sessions
                        .Where(s => s.SessionDate.Date >= baseSession.SessionDate.Date && s.RepeatId == baseSession.RepeatId)
                        .ToList();
                    return sessions;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Session> GetSessionOfTeacherOnDate(int userId, DateTime sessionDate)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Session> sessions = context.Sessions
                        .Include(s => s.TeachingInformation)
                        .Include(o => o.TeachingInformation.Subject)
                        .Include(o => o.TeachingInformation.Class)
                        .Where(s => s.SessionDate.Date == sessionDate.Date && s.TeachingInformation.TeacherId == userId)
                        .OrderBy(s => s.SessionNumber)
                        .ToList();
                    return sessions;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Session> GetSessionOfTeacherFromDate(int teacherId, DateTime weekStartDate)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Session> sessions = context.Sessions
                        .Include(s => s.TeachingInformation)
                        .Include(o => o.TeachingInformation.Subject)
                        .Include(o => o.TeachingInformation.Class)
                        .Where(s => s.SessionDate.Date >= weekStartDate.Date && s.TeachingInformation.TeacherId == teacherId)
                        .ToList();
                    return sessions;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int GetSessionPositionInSyllabus(int sessionId, int classId, int semesterId, int subjectId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Session> sessions = context.Sessions
                        .Include(s => s.TeachingInformation)
                        .Where(s => s.TeachingInformation.ClassId == classId
                            && s.TeachingInformation.SchoolYearId == semesterId
                            && s.TeachingInformation.SubjectId == subjectId)
                        .OrderBy(s => s.SessionNumber).OrderBy(s => s.SessionDate.Date)
                        .ToList();
                    int sessionPosition = -1;
                    for (int i = 0; i < sessions.Count; i++)
                    {
                        if (sessions[i].Id == sessionId)
                        {
                            sessionPosition = i;
                            break;
                        }
                    }
                    return sessionPosition;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void AddSession(Session newSession)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Sessions.Add(newSession);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void AddSessionList(List<Session> addSessionList)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Sessions.AddRange(addSessionList);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateSession(Session updateSession)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(updateSession).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void AddSessionRepeat(SessionRepeat repeatInfor)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.SessionRepeats.Add(repeatInfor);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void deleteSessionsUntilSemesterEnd(DateTime sessionDate, int? repeatId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Session> sessions = context.Sessions
                        .Where(s => s.SessionDate.Date >= sessionDate.Date && s.RepeatId == repeatId)
                        .ToList();
                    context.Sessions.RemoveRange(sessions);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteSession(int sessionId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    Session deleteSession = context.Sessions.FirstOrDefault(s => s.Id == sessionId);
                    context.Sessions.Remove(deleteSession);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteListSession(List<Session> sessionInSemester)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Sessions.RemoveRange(sessionInSemester);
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