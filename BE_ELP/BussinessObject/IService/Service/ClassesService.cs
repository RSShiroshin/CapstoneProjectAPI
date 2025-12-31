using AutoMapper;
using ELP_BussinessLogic.DTOs.ClassesDTOs;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class ClassesService : IClassesService
    {
        private ClassesDAO classDAO;
        private SessionDAO sessionDAO;
        private IMapper mapper;

        public ClassesService(ClassesDAO classDAO, SessionDAO sessionDAO, IMapper mapper)
        {
            this.classDAO = classDAO;
            this.sessionDAO = sessionDAO;
            this.mapper = mapper;
        }

        public List<ClassDTO> GetListClassesBySchoolIdAndGrade(int schoolId, int grade)
        {
            try
            {
                List<Class> classes = classDAO.GetListClassesBySchoolIdAndGrade(schoolId, grade);
                List<ClassDTO> dtos = mapper.Map<List<ClassDTO>>(classes);

                return dtos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool CheckDuplicateClassName(string className, int schoolId)
        {
            try
            {
                Class classCheck = classDAO.GetClassByName(className, schoolId);
                if (classCheck == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void CreateClass(ClassDTO classes)
        {
            try
            {
                Class createClass = new Class
                {
                    ClassName = classes.ClassName,
                    Grade = classes.Grade,
                    HomeroomTeacherId = classes.HomeroomTeacher.Id,
                    SchoolId = classes.SchoolId
                };
                classDAO.CreateClass(createClass);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateClass(ClassDTO classes)
        {
            try
            {
                Class updateClass = new Class
                {
                    Id = classes.Id,
                    ClassName = classes.ClassName,
                    Grade = classes.Grade,
                    HomeroomTeacherId = classes.HomeroomTeacher.Id,
                    SchoolId = classes.SchoolId
                };
                classDAO.UpdateClass(updateClass);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteClass(int classId)
        {
            try
            {
                List<Session> sessions = sessionDAO.GetSessionsOfClassFromDate(classId, DateTime.Now.ToLocalTime());
                if (sessions.Count > 0)
                {
                    throw new Exception("Xóa thất bại! Lớp hiện tại còn tiết chưa dạy");
                }
                classDAO.DeleteClass(classId);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}