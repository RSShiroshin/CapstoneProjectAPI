using AutoMapper;
using ELP_BussinessLogic.DTOs.SemesterDTOs;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class SemesterService : ISemesterService
    {
        private SemesterDAO dao;
        private TeachingInformationDAO teachingInformationDAO;
        private SessionDAO sessionDAO;
        private IMapper mapper;

        public SemesterService(SemesterDAO dao, TeachingInformationDAO teachingInformationDAO, SessionDAO sessionDAO, IMapper mapper)
        {
            this.dao = dao;
            this.teachingInformationDAO = teachingInformationDAO;
            this.sessionDAO = sessionDAO;
            this.mapper = mapper;
        }

        public bool checkDuplicateSemester(DateTime startTime, DateTime endTime, int schoolId)
        {
            try
            {
                SchoolYear? result = dao.checkDuplicateSemester(startTime, endTime, schoolId);
                if (result != null)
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

        public List<ListSemesterDTO> GetListSemesterOfSchool(int schoolId)
        {
            try
            {
                List<ListSemesterDTO> list = mapper.Map<List<ListSemesterDTO>>(dao.GetListSemesterOfSchool(schoolId));

                return list;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<SemesterWeekDTO> GetListWeekOfSemester(int semesterId)
        {
            try
            {
                List<SemesterWeekDTO> list = new List<SemesterWeekDTO>();
                SchoolYear schoolYear = dao.GetSemesterById(semesterId);

                //Add first week to list
                int firstWeekId = 1;
                DateTime firstSemesterMonday = new DateTime();
                DateTime firstSemesterSunday = new DateTime();
                //Nếu ko phải thứ 2 thì đưa tuần đầu về thứ 2
                if (schoolYear.StartTime.DayOfWeek != DayOfWeek.Monday)
                {
                    firstSemesterMonday = schoolYear.StartTime.AddDays(1 - (double)schoolYear.StartTime.DayOfWeek);
                    firstSemesterSunday = firstSemesterMonday.AddDays(6);
                }
                else
                {
                    firstSemesterMonday = schoolYear.StartTime;
                    firstSemesterSunday = firstSemesterMonday.AddDays(6);
                }
                SemesterWeekDTO firstWeek = new SemesterWeekDTO
                {
                    id = firstWeekId,
                    name = firstSemesterMonday.Day + "/" + firstSemesterMonday.Month
                        + "-" + firstSemesterSunday.Day + "/" + firstSemesterSunday.Month,
                    weekStartTime = firstSemesterMonday,
                    weekEndTime = firstSemesterSunday,
                };
                list.Add(firstWeek);

                //Add following week to list
                int currentWeekId = firstWeekId + 1;
                DateTime currentWeekMonday = firstSemesterMonday.AddDays(7);
                DateTime currentWeekSunday = firstSemesterSunday.AddDays(7);
                SemesterWeekDTO currentWeek = new SemesterWeekDTO();
                while (currentWeekMonday.Date < schoolYear.EndTime.Date)
                {
                    currentWeek = new SemesterWeekDTO
                    {
                        id = currentWeekId,
                        name = currentWeekMonday.Day + "/" + currentWeekMonday.Month
                            + "-" + currentWeekSunday.Day + "/" + currentWeekSunday.Month,
                        weekStartTime = currentWeekMonday,
                        weekEndTime = currentWeekSunday,
                    };
                    list.Add(currentWeek);
                    currentWeekId = currentWeekId + 1;
                    currentWeekMonday = currentWeekMonday.AddDays(7);
                    currentWeekSunday = currentWeekSunday.AddDays(7);
                }

                return list;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void CreateSemester(CreateSemesterDTO semester)
        {
            try
            {
                TimeSpan duration = semester.EndTime - semester.StartTime;
                double totalDays = duration.TotalDays;
                int numberOfWeeks = (int)Math.Ceiling(totalDays / 7);
                if (numberOfWeeks < 35)
                {
                    throw new Exception("Tạo mới thất bại! Không đủ số tuần quy định của năm học (hiện tại: " + numberOfWeeks + "/35 tuần)");
                }

                semester.Name = semester.StartTime.Year + "-" + semester.EndTime.Year;
                dao.CreateSemester(mapper.Map<SchoolYear>(semester));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteSemester(int semesterId)
        {
            try
            {
                SchoolYear semester = dao.GetSemesterById(semesterId);
                List<int> teachingInforIds = teachingInformationDAO.GetListTeachingInforInSemester(semesterId).Select(o => o.Id).ToList();
                List<Session> sessionInSemesterFromNow = teachingInformationDAO.GetSessionsFromDateByTeachingInforIds(teachingInforIds, DateTime.Now.ToLocalTime().Date);
                if (sessionInSemesterFromNow.Count > 0)
                {
                    throw new Exception("Xóa thất bại! Kỳ hiện tại còn tiết chưa dạy");
                }
                else
                {
                    List<Session> sessionInEntireSemester = teachingInformationDAO.GetSessionsFromDateByTeachingInforIds(teachingInforIds, semester.StartTime.Date);
                    sessionDAO.DeleteListSession(sessionInEntireSemester);
                    teachingInformationDAO.DeleteListTeachingInfor(teachingInforIds);
                }
                dao.DeleteSemester(semesterId);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}