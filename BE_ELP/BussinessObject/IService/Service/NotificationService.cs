using AutoMapper;
using ELP_BussinessLogic.DTOs.NotificationDTOs;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class NotificationService : INotificationService
    {
        private readonly NotificationDAO dao;
        private readonly SchoolDAO schoolDAO;
        private readonly DepartmentDAO departmentDAO;
        private readonly UserDAO userDAO;
        private readonly IMapper mapper;
        private readonly DateTime Time = DateTime.Now.ToLocalTime();
        public NotificationService(NotificationDAO dao, SchoolDAO schoolDAO, DepartmentDAO departmentDAO, UserDAO userDAO, IMapper mapper)
        {
            this.dao = dao;
            this.departmentDAO = departmentDAO;
            this.userDAO = userDAO;
            this.mapper = mapper;
            this.schoolDAO = schoolDAO;
        }

        public async Task<List<NotificationDTO>> GetNotificationByUser(int userId)
        {
            try
            {
                List<NotificationDTO> list = mapper.Map<List<NotificationDTO>>(await dao.GetNotificationByUser(userId));
                return list;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SendNotifyForUser(string message, int userId)
        {
            try
            {
                NotificationDTO notification = new NotificationDTO
                {
                    Message = message,
                    Time = Time,
                    IsReaded = false,
                    UserId = userId
                };
                dao.SaveNotification(mapper.Map<ELP_DataAccess.Models.Notification>(notification));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SendNotifyForDepartment(string message, int deparmentId)
        {
            try
            {
                List<User> userInDepartment = departmentDAO.GetTeacherOfDepartment(deparmentId);
                List<NotificationDTO> listNoti = new List<NotificationDTO>();
                foreach (User user in userInDepartment)
                {
                    NotificationDTO notification = new NotificationDTO
                    {
                        Message = message,
                        Time = Time,
                        IsReaded = false,
                        UserId = user.Id
                    };
                    listNoti.Add(notification);
                }
                dao.SaveListNotification(mapper.Map<List<ELP_DataAccess.Models.Notification>>(listNoti));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SendNotifyForSchool(string message, int schoolId)
        {
            try
            {
                List<User> userInSchool = userDAO.GetTeachersBySchoolId(schoolId);
                List<NotificationDTO> listNoti = new List<NotificationDTO>();
                foreach (User user in userInSchool)
                {
                    NotificationDTO notification = new NotificationDTO
                    {
                        Message = message,
                        Time = Time,
                        IsReaded = false,
                        UserId = user.Id
                    };
                    listNoti.Add(notification);
                }
                dao.SaveListNotification(mapper.Map<List<ELP_DataAccess.Models.Notification>>(listNoti));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SendNotifyForAllSchoolInSystem(string message)
        {
            try
            {
                var listPrin = new List<User>();
                schoolDAO.GetSchools().ForEach(x =>
                {
                    listPrin.Add(userDAO.GetPrincipalOfSchool(x.Id));
                });
                listPrin.ForEach(x =>
                {
                    dao.SaveNotification(new ELP_DataAccess.Models.Notification
                    {
                        IsReaded = false,
                        Message = message,
                        UserId = x.Id,
                        Time = Time
                    });
                });
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void SendNotifyForAllUserInSystem(string message)
        {
            try
            {
                List<User> userInSystem = userDAO.GetAllUserInSystem();
                List<NotificationDTO> listNoti = new List<NotificationDTO>();
                foreach (User user in userInSystem)
                {
                    NotificationDTO notification = new NotificationDTO
                    {
                        Message = message,
                        Time = Time,
                        IsReaded = false,
                        UserId = user.Id
                    };
                    listNoti.Add(notification);
                }
                dao.SaveListNotification(mapper.Map<List<ELP_DataAccess.Models.Notification>>(listNoti));
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void ChangeNotifyStatus(int id)
        {
            try
            {
                dao.ChangeNotifyStatus(id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void ChangeListNotifyStatus(List<NotificationDTO> notis)
        {
            try
            {
                foreach (NotificationDTO notification in notis)
                {
                    dao.ChangeNotifyStatus(notification.Id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}