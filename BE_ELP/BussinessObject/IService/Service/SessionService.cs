using AutoMapper;
using ELP_BussinessLogic.DTOs.SessionDTOs;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class SessionService : ISessionService
    {
        private SessionDAO sessionDAO;
        private SubjectDAO subjectDAO;
        private TeachingInformationDAO teachingInforDAO;
        private SemesterDAO semesterDAO;
        private LessonDAO lessonDAO;
        private IMapper mapper;

        public SessionService(SessionDAO sessionDAO, SubjectDAO subjectDAO, TeachingInformationDAO teachingInforDAO, SemesterDAO semesterDAO, LessonDAO lessonDAO, IMapper mapper)
        {
            this.sessionDAO = sessionDAO;
            this.subjectDAO = subjectDAO;
            this.teachingInforDAO = teachingInforDAO;
            this.semesterDAO = semesterDAO;
            this.lessonDAO = lessonDAO;
            this.mapper = mapper;
        }

        public List<WeekTimeTableDTO> GetWeekTimeTableOfClass(int classId, DateTime weekStartDate, DateTime weekEndDate)
        {
            try
            {
                List<WeekTimeTableDTO> listTimeTable = new List<WeekTimeTableDTO>();
                DateTime sessionDate = weekStartDate;
                while (sessionDate.Date <= weekEndDate.Date)
                {
                    WeekTimeTableDTO weekTimeTable = new WeekTimeTableDTO();
                    weekTimeTable.dayOfWeek = sessionDate.DayOfWeek + 1;

                    //Mặc định có 5 tiết trống
                    List<SessionDetailDTO> sessionsOfDay = new List<SessionDetailDTO>();
                    for (int i = 1; i <= 5; i++)
                    {
                        SessionDetailDTO ses = new SessionDetailDTO
                        {
                            Id = 0,
                            session = i
                        };
                        sessionsOfDay.Add(ses);
                    }
                    //Nếu có tiết không trống thì thay tiết trống thành không trống
                    List<SessionDetailDTO> sessions = mapper.Map<List<SessionDetailDTO>>(sessionDAO.GetSessionsOfClassByDate(classId, sessionDate));
                    if (sessions != null && sessions.Count > 0)
                    {
                        foreach (SessionDetailDTO ses in sessions)
                        {
                            sessionsOfDay[ses.session - 1] = ses;
                        }
                    }
                    weekTimeTable.data = sessionsOfDay;
                    listTimeTable.Add(weekTimeTable);
                    sessionDate = sessionDate.AddDays(1);
                }

                return listTimeTable;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<SessionHompageDTO> GetSessionOfTeacherOnDate(int userId, DateTime sessionDate)
        {
            try
            {
                List<Session> sessions = sessionDAO.GetSessionOfTeacherOnDate(userId, sessionDate);
                List<SessionHompageDTO> sessionDTOs = mapper.Map<List<SessionHompageDTO>>(sessions);
                for (int i = 0; i < sessions.Count; i++)
                {
                    int position = sessionDAO.GetSessionPositionInSyllabus(sessions[i].Id, sessions[i].TeachingInformation.ClassId
                        , sessions[i].TeachingInformation.SchoolYearId, sessions[i].TeachingInformation.SubjectId);

                    if (position >= 0)
                    {
                        List<Lesson> syllabus = lessonDAO.GetListLessonOfSubject(sessionDTOs[i].SubjectId);
                        int totalSyllabusSession = syllabus.Sum(x => x.NumberOfSession);
                        if (totalSyllabusSession > position)
                        {
                            int currentTotalSession = 0;
                            int lastTotalSession = 0;
                            for (int j = 0; j < syllabus.Count; j++)
                            {
                                currentTotalSession = lastTotalSession + syllabus[j].NumberOfSession;
                                if (lastTotalSession <= position && position < currentTotalSession)
                                {
                                    Lesson lesson = syllabus[j];
                                    sessionDTOs[i].LessonId = lesson.Id;
                                    sessionDTOs[i].LessonName = lesson.LessonName;
                                    break;
                                }
                                else
                                {
                                    lastTotalSession = currentTotalSession;
                                }
                            }
                        }
                    }
                }
                return sessionDTOs;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ModifyTimeTableSession(List<ModifyTimeTableSessionDTO> request)
        {
            try
            {
                DateTime firstMonday = request[0].startTime;
                List<string> errorSessions = new List<string>();
                //Add lần lượt sesstion từng thứ
                foreach (ModifyTimeTableSessionDTO day in request)
                {
                    //lấy ngày tạo session
                    DateTime sessionsDate = firstMonday.AddDays((double)day.dayOfWeek - 2);

                    //Lấy từng session của ngày ra thao tác
                    foreach (AddSessionDataTDO session in day.data)
                    {
                        //Kiểm tra xem teacher của session này có đang bị trùng ở cùng tiết ở lớp khác không
                        List<Session> sessionsOfTeacherOnDateOnSessionNumber = sessionDAO.GetSessionOfTeacherOnDate(session.teacherId, sessionsDate)
                            .Where(o => o.TeachingInformation.ClassId != day.classId && o.SessionNumber == session.session)
                            .ToList();
                        //Nếu giáo viên ở session hiện chỉnh sửa bị trùng ở cùng tiết ở lớp khác thì nhảy sang tiết sau
                        if (session.isDelete == 0 && sessionsOfTeacherOnDateOnSessionNumber.Count > 0)
                        {
                            errorSessions.Add("Tiết " + session.session + " Thứ " + (int)(day.dayOfWeek));
                            continue;
                        }

                        //Kiểm tra xem môn ở tiết này đã full chương trình chưa
                        bool isSubjectFull = CheckSubjectFullSyllabus(session.subject);
                        Subject subject = subjectDAO.GetSubject(session.subject);
                        if (!isSubjectFull)
                        {
                            errorSessions.Add("Môn " + subject.SubjectName + " chưa được làm đầy đủ khung chương trình, ");
                        }

                        //Kiểm tra TeachingInformation tồn tại chưa, tạo mới nếu chưa
                        TeachingInformation? currentSessionInfor = teachingInforDAO
                            .FindTeachingInformation(day.classId, day.semesterId, session.subject, session.teacherId);
                        if (currentSessionInfor == null)
                        {
                            TeachingInformation newTeachingInformation = new TeachingInformation
                            {
                                ClassId = day.classId,
                                SchoolYearId = day.semesterId,
                                SubjectId = session.subject,
                                TeacherId = session.teacherId
                            };
                            teachingInforDAO.AddTeachingInformation(newTeachingInformation);
                            currentSessionInfor = newTeachingInformation;
                        }
                        //Kiểm tra xem session có phải tạo mới không
                        if (session.isNew == 1)
                        {
                            //Logic cho tạo mới
                            Session baseSession = new Session
                            {
                                Id = 0,
                                SessionDate = sessionsDate,
                                TeachingInformationId = currentSessionInfor.Id,
                                RepeatId = null,
                                SessionNumber = session.session
                            };
                            //kiểm tra repeat, nếu ko thì chỉ thay đổi, chỉnh sửa 1 slot, nếu có thì sửa từ hiện tại đến cuối kỳ
                            if (session.repeat == null || session.repeat == 0)
                            {
                                sessionDAO.AddSession(baseSession);
                            }
                            else
                            {
                                AddNewSessionsUntilSemesterEnd(baseSession, day.semesterId, (int)session.repeat);
                            }
                        }
                        else
                        {
                            Session existedSession = sessionDAO.GetSessionById(session.Id);

                            if (session.isDelete == 1)
                            {
                                if (session.repeat == 0 || session.repeat == null || existedSession.Repeat == null)
                                {
                                    sessionDAO.DeleteSession(existedSession.Id);
                                    continue;
                                }
                                else
                                {
                                    sessionDAO.deleteSessionsUntilSemesterEnd(existedSession.SessionDate, existedSession.RepeatId);
                                    continue;
                                }
                            }
                            //Logic update
                            //nếu session có lặp và quy tắc lặp hoặc teaching infor bị đổi
                            if (existedSession.TeachingInformationId != currentSessionInfor.Id
                                || (existedSession.Repeat != null && session.repeat != null
                                    && existedSession.Repeat.RepeatGap != session.repeat))
                            {
                                //xóa các tiết chứa teaching information từ tuần hiện tại đến cuối kỳ
                                sessionDAO.deleteSessionsUntilSemesterEnd(existedSession.SessionDate, existedSession.RepeatId);

                                //Add Session với quy tắc lặp mới vào
                                existedSession.SessionDate = sessionsDate;
                                existedSession.TeachingInformationId = currentSessionInfor.Id;

                                //Add mới các session sau
                                AddNewSessionsUntilSemesterEnd(existedSession, day.semesterId, (int)session.repeat);
                            }
                        }
                    }
                }

                if (errorSessions.Count > 0)
                {
                    string mess = "Các tiết sau chỉnh sửa thất bại do giáo viên hiện bị trùng tiết ở lớp khác: " + "\n";
                    foreach (string errorSession in errorSessions)
                    {
                        mess += errorSession + "\n";
                    }
                    throw new Exception(mess);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private bool CheckSubjectFullSyllabus(int subjectId)
        {
            try
            {
                Subject subject = subjectDAO.GetSubject(subjectId);
                List<Lesson> syllabus = lessonDAO.GetListLessonOfSubject(subjectId);
                int totalSyllabusSession = syllabus.Sum(x => x.NumberOfSession);
                if (totalSyllabusSession >= subject.TotalNumberOfSession)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void AddNewSessionsUntilSemesterEnd(Session baseSession, int semesterId, int repeat)
        {
            try
            {
                //lấy semester
                SchoolYear semester = semesterDAO.GetSemesterById(semesterId);
                //tạo session repeat mới
                SessionRepeat repeatInfor = new SessionRepeat
                {
                    Freq = "WEEKLY",
                    RepeatGap = repeat,
                    ByDay = baseSession.SessionDate.DayOfWeek.ToString(),
                    Until = semester.EndTime
                };
                sessionDAO.AddSessionRepeat(repeatInfor);
                int repeatId = repeatInfor.Id;
                baseSession.RepeatId = repeatId;

                //tạo session từ hiện tại đến cuối kỳ
                Session currentSession = baseSession;
                List<Session> addSessionList = new List<Session>();
                while (currentSession.SessionDate.Date < semester.EndTime.Date)
                {
                    Session addSession = new Session();
                    addSession.Id = 0;
                    addSession.SessionNumber = currentSession.SessionNumber;
                    addSession.SessionDate = currentSession.SessionDate;
                    addSession.RepeatId = currentSession.RepeatId;
                    addSession.TeachingInformationId = currentSession.TeachingInformationId;

                    addSessionList.Add(addSession);
                    currentSession.SessionDate = currentSession.SessionDate.AddDays(7);
                }
                sessionDAO.AddSessionList(addSessionList);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteSession(int sessionId, int repeat)
        {
            try
            {
                var deleteSession = sessionDAO.GetSessionById(sessionId);
                if (repeat == 0 || deleteSession.Repeat == null)
                {
                    sessionDAO.DeleteSession(sessionId);
                }
                else
                {
                    sessionDAO.deleteSessionsUntilSemesterEnd(deleteSession.SessionDate, deleteSession.RepeatId);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}