using ELP_BussinessLogic.DTOs.UserDTOs;
using ELP_BussinessLogic.Utility;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService
{
    public interface IUserService
    {
        UserDTO GetUserById(int id);

        UserLoginDTO? GetUserLogin(string email, string password);

        UserLoginDTO? GetUserLogin(string indentity, bool TokenOrEmail);

        void UpdateUserPassword(int userId, string password);

        void ConnectGmail(int userId, string gmail);

        void DisconnectGmail(int userId, string gmail);

        UserDTO? GetUserByEmail(string email);

        List<SelectTeacherDTO> GetTeachersBySchoolId(int schoolId);

        int TotalTeacher(int PrincipalId);

        int AddPrincipal(User u);

        int UpdatePrincipal(User u);

        List<SubjectTeacherDetail> GetTeachersBySubjectId(int subjectId, int schoolId);

        public List<TeacherDTO> GetTeacherWithSubject(int schoolId);

        User GetPrincipal(int schoolId);

        public TeacherDTO? AddTeacherWithSubject(TeacherDTO teacher, int schoolId);

        public List<TeacherDTO?> AddTeacherWithSubject(List<TeacherDTO> teacher, int schoolId);

        public void UpdateTeacher(TeacherDTO teacher, int schoolId);

        public void UpdateTeacher(List<TeacherDTO> teacher, int schoolId);

        public void DeleteTeacherWithSubject(int teacherId);

        public void DeleteTeacherWithSubject(List<int> teacherId);

        void AddRoleToUser(int userId, RoleOfUser roleOfUser);

        List<SelectTeacherDTO> GetNotHomeRoomTeachersOfSchoolToSelect(int schoolId);
    }
}