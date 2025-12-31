using ELP_BussinessLogic.DTOs.NotificationDTOs;

namespace ELP_BussinessLogic.IService
{
    public interface INotificationService
    {
        public Task<List<NotificationDTO>> GetNotificationByUser(int userId);

        public void SendNotifyForUser(string message, int userId);

        public void SendNotifyForDepartment(string message, int deparmentId);

        public void SendNotifyForSchool(string message, int schoolId);

        void SendNotifyForAllSchoolInSystem(string message);

        public void SendNotifyForAllUserInSystem(string message);

        public void ChangeNotifyStatus(int id);

        void ChangeListNotifyStatus(List<NotificationDTO> notis);
    }
}