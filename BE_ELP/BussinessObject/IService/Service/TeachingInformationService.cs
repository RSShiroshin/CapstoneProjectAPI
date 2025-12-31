using AutoMapper;
using ELP_BussinessLogic.DTOs.TeachingInforDTOs;
using ELP_BussinessLogic.DTOs.UserDTOs;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class TeachingInformationService : ITeachingInformationService
    {
        private TeachingInformationDAO dao;
        private SemesterDAO semesterDAO;
        private SubjectDAO subjectDAO;
        private UserDAO userDAO;
        private ClassesDAO classDAO;
        private SessionDAO sessionDAO;
        private INotificationService notificationService;
        private IMapper mapper;

        public TeachingInformationService(TeachingInformationDAO dao, SemesterDAO semesterDAO, SubjectDAO subjectDAO
            , UserDAO userDAO, ClassesDAO classDAO, SessionDAO sessionDAO, INotificationService notificationService, IMapper mapper)
        {
            this.dao = dao;
            this.semesterDAO = semesterDAO;
            this.subjectDAO = subjectDAO;
            this.userDAO = userDAO;
            this.classDAO = classDAO;
            this.sessionDAO = sessionDAO;
            this.notificationService = notificationService;
            this.mapper = mapper;
        }

        public void AssignTeacherToSubjectOfClassInSemester(AddTeachingInforDTO request)
        {
            try
            {
                if (request.Id == 0)
                {
                    dao.AddTeachingInformation(mapper.Map<TeachingInformation>(request));
                }
                else
                {
                    TeachingInformation? teachingInfor = dao.FindTeachingInformation(request.ClassId, request.SemesterId, request.SubjectId, request.TeacherId);
                    int modifiedTeachingInforId = 0;
                    //List<int> teachingInformations = dao.GetTeachingInforIdBySemesterClassSubject(request.SchoolYearId, request.ClassId, request.SubjectId);
                    //List<Session> sessionsOfCurrentTeaching = dao.GetSessionsFromDateByTeachingInforIds(teachingInformations, request.weekStartDate);

                    if (teachingInfor == null)
                    {
                        dao.UpdateTeachingInformation(mapper.Map<TeachingInformation>(request));
                        modifiedTeachingInforId = request.Id;
                    }
                    else
                    {
                        modifiedTeachingInforId = teachingInfor.Id;
                    }
                }
                //Notification
                Subject subject = subjectDAO.GetSubject(request.SubjectId);
                Class classes = classDAO.GetClassById(request.ClassId);
                SchoolYear semester = semesterDAO.GetSemesterById(request.SemesterId);
                string message = "Bạn đã được phân công dạy môn " + subject.SubjectName + " lớp " + classes.ClassName + " năm học " + semester.SchoolYearName;
                notificationService.SendNotifyForUser(message, request.TeacherId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool CheckIfTeacherHaveSessionLeft(AddTeachingInforDTO teachingInfor)
        {
            try
            {
                List<Session> sessionsOfOldTeacher = new List<Session>();
                if (teachingInfor.Id != 0)
                {
                    //lấy re các tiết của giáo viên trong lớp từ ngày hiện tại
                    TeachingInformation existedInfor = dao.GetTeachingInforById(teachingInfor.Id);
                    sessionsOfOldTeacher = sessionDAO.GetSessionOfTeacherFromDate(existedInfor.TeacherId, DateTime.Now.ToLocalTime())
                        .Where(o => o.TeachingInformation.ClassId == existedInfor.ClassId && o.TeachingInformation.SubjectId == existedInfor.SubjectId)
                        .ToList();
                }
                //List<Session> sessionsOfNewTeacher = sessionDAO.GetSessionOfTeacherFromDate(teachingInfor.TeacherId, DateTime.Now.ToLocalTime());
                if (sessionsOfOldTeacher.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<SelectTeacherDTO> GetListTeacherTeachingByCLassId(int classId)
        {
            try
            {
                Class classes = classDAO.GetClassById(classId);
                SchoolYear semester = semesterDAO.GetNearestSemester(DateTime.Now.ToLocalTime(), classes.SchoolId);
                List<SelectTeacherDTO> list = new List<SelectTeacherDTO>();
                if (semester == null)
                {
                    return list;
                }
                list = mapper.Map<List<SelectTeacherDTO>>(dao.GetListTeacherTeachingByCLassId(classId, semester.Id));
                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<SelectTeacherDTO> GetListTeacherTeachingBySubject(int subjectId)
        {
            try
            {
                Subject subject = subjectDAO.GetSubject(subjectId);
                SchoolYear semester = semesterDAO.GetNearestSemester(DateTime.Now.ToLocalTime(), subject.SchoolId);
                List<SelectTeacherDTO> list = new List<SelectTeacherDTO>();
                if (semester == null)
                {
                    return list;
                }
                list = mapper.Map<List<SelectTeacherDTO>>(dao.GetListTeacherTeachingBySubject(subjectId, semester.Id));
                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<ListTeachingInforDTO> GetListTeachingInforOfClassInSemester(int classId, int semesterId, DateTime weekStartDate, DateTime weekEndDate)
        {
            try
            {
                List<ListTeachingInforDTO> listResult = new List<ListTeachingInforDTO>();
                var curClass = classDAO.GetClassById(classId);
                List<Subject> subjects = subjectDAO.GetListSubjectByGrade(curClass.Grade, curClass.SchoolId);

                // Sử dụng Dictionary để lưu thông tin về môn học
                Dictionary<int, ListTeachingInforDTO> subjectDict = new Dictionary<int, ListTeachingInforDTO>();

                foreach (Subject subject in subjects)
                {
                    // Khởi tạo đối tượng ListTeachingInforDTO cho mỗi môn học và thêm vào Dictionary
                    subjectDict.Add(subject.Id, new ListTeachingInforDTO
                    {
                        id = 0,
                        subjectId = subject.Id,
                        subject = subject.SubjectName,
                        teacherId = 0,
                        name = null,
                        selectTeacherList = mapper.Map<List<SelectTeacherDTO>>(userDAO.GetTeachersCanTeachSubject(subject.Id))
                    });
                }

                // Lấy danh sách thông tin giảng dạy từ cơ sở dữ liệu
                List<ListTeachingInforDTO> teachingInforsInDB = mapper
                    .Map<List<ListTeachingInforDTO>>(dao.GetListTeachingInforOfClassInSemester(classId, semesterId, weekStartDate, weekEndDate));

                // Cập nhật thông tin từ danh sách giảng dạy trong cơ sở dữ liệu vào Dictionary
                foreach (var inforDb in teachingInforsInDB)
                {
                    if (subjectDict.ContainsKey(inforDb.subjectId))
                    {
                        inforDb.selectTeacherList = mapper.Map<List<SelectTeacherDTO>>(userDAO.GetTeachersCanTeachSubject(inforDb.subjectId));
                        subjectDict[inforDb.subjectId] = inforDb;
                    }
                }

                // Chuyển dữ liệu từ Dictionary vào danh sách kết quả
                listResult.AddRange(subjectDict.Values);

                return listResult;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}