using AutoMapper;
using ELP_BussinessLogic.DTOs.RoleDTOs;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_BussinessLogic.DTOs.UserDTOs;
using ELP_BussinessLogic.Utility;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class UserService : IUserService
    {
        private readonly UserDAO _userDAO;
        private readonly RoleDAO _roleDAO;
        private readonly SchoolDAO _schoolDAO;
        private readonly IMapper _mapper;
        private readonly SubjectDAO _subjectDAO;
        private readonly DepartmentDAO _departmentDAO;

        public UserService(UserDAO userDAO, RoleDAO roleDAO, SchoolDAO schoolDAO, IMapper mapper, SubjectDAO subjectDAO, DepartmentDAO departmentDAO)
        {
            _userDAO = userDAO;
            _roleDAO = roleDAO;
            _schoolDAO = schoolDAO;
            _mapper = mapper;
            _subjectDAO = subjectDAO;
            _departmentDAO = departmentDAO;
        }

        public UserDTO? GetUserByEmail(string email)
        {
            return _mapper.Map<UserDTO>(_userDAO.GetUserByEmail(email));
        }
        public int AddPrincipal(User u)
        {
            try
            {
                return _userDAO.SavePrincipal(u);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public UserDTO GetUserById(int id)
        {
            try
            {
                return _mapper.Map<UserDTO>(_userDAO.GetUserById(id));
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public UserLoginDTO? GetUserLogin(string email, string password)
        {
            try
            {
                User? u = _userDAO.GetUserLogin(email, password);
                if (u == null)
                {
                    return null;
                }
                List<RoleDTO> userRoles = _mapper.Map<List<RoleDTO>>(_roleDAO.GetRoleByUserId(u.Id));
                UserLoginDTO userLoginDTO;
                if (userRoles.FirstOrDefault(x => x.Id == 4) != null)
                {
                    userLoginDTO = new UserLoginDTO
                    {
                        Id = u.Id,
                        Fullname = u.Fullname,
                        Email = u.Email,
                        Password = u.Password,
                        Dob = u.Dob,
                        AcademicLevel = u.AcademicLevel,
                        Roles = userRoles,
                        SchoolId = 0,
                        SchoolLevel = 0,
                        RefreshToken = u.RefreshToken
                    };
                }
                else
                {
                    School? UserSchool = _schoolDAO.GetSchool(u.SchoolId);
                    userLoginDTO = new UserLoginDTO
                    {
                        Id = u.Id,
                        Fullname = u.Fullname,
                        Email = u.Email,
                        Password = u.Password,
                        Dob = u.Dob,
                        AcademicLevel = u.AcademicLevel,
                        Roles = userRoles,
                        SchoolId = UserSchool.Id,
                        SchoolLevel = UserSchool.SchoolLevel,
                        RefreshToken = u.RefreshToken
                    };
                }
                return userLoginDTO;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public UserLoginDTO? GetUserLogin(string indentity, bool TokenOrEmail)
        {
            try
            {
                User? u;
                if (TokenOrEmail)
                {
                    u = _userDAO.GetUserByGmail(indentity);
                }
                else
                {
                    u = _userDAO.GetUserByRefershToken(indentity);
                }
                if (u == null)
                {
                    return null;
                }
                List<RoleDTO> userRoles = _mapper.Map<List<RoleDTO>>(_roleDAO.GetRoleByUserId(u.Id));
                UserLoginDTO userLoginDTO;
                if (userRoles.FirstOrDefault(x => x.Id == 4) != null)
                {
                    userLoginDTO = new UserLoginDTO
                    {
                        Id = u.Id,
                        Fullname = u.Fullname,
                        Email = u.Email,
                        Password = u.Password,
                        Dob = u.Dob,
                        AcademicLevel = u.AcademicLevel,
                        Roles = userRoles,
                        SchoolId = 0,
                        SchoolLevel = 0,
                        RefreshToken = u.RefreshToken
                    };
                }
                else
                {
                    School? UserSchool = _schoolDAO.GetSchool(u.SchoolId);
                    userLoginDTO = new UserLoginDTO
                    {
                        Id = u.Id,
                        Fullname = u.Fullname,
                        Email = u.Email,
                        Password = u.Password,
                        Dob = u.Dob,
                        AcademicLevel = u.AcademicLevel,
                        Roles = userRoles,
                        SchoolId = UserSchool.Id,
                        SchoolLevel = UserSchool.SchoolLevel,
                        RefreshToken = u.RefreshToken
                    };
                }
                return userLoginDTO;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void UpdateUserPassword(int userId, string password)
        {
            _userDAO.UpdatePasswordUser(userId, password);
        }

        public List<SelectTeacherDTO> GetTeachersBySchoolId(int schoolId)
        {
            try
            {
                List<SelectTeacherDTO> listTeacher = _mapper.Map<List<SelectTeacherDTO>>(_userDAO.GetTeachersBySchoolId(schoolId));
                return listTeacher;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public List<SelectTeacherDTO> GetNotHomeRoomTeachersOfSchoolToSelect(int schoolId)
        {
            try
            {
                List<SelectTeacherDTO> listTeacher = _mapper.Map<List<SelectTeacherDTO>>(_userDAO.GetNotHomeRoomTeachersOfSchoolToSelect(schoolId));
                return listTeacher;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public int TotalTeacher(int schoolId)
        {
            int totalTeacher = 0;
            try
            {
                totalTeacher = _userDAO.TotalTeacher(schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return totalTeacher;
        }

        public int UpdatePrincipal(User u)
        {
            try
            {
                return _userDAO.UpdatePrincipal(u);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public List<SubjectTeacherDetail> GetTeachersBySubjectId(int subjectId, int schoolId)
        {
            List<SubjectTeacherDetail> teachers = new List<SubjectTeacherDetail>();
            try
            {
                teachers = _userDAO.GetTeachersBySubjectId(subjectId, schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return teachers;
        }

        public User? GetPrincipal(int schoolId)
        {
            try
            {
                return _userDAO.GetPrincipalOfSchool(schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public List<TeacherDTO> GetTeacherWithSubject(int schoolId)
        {
            var listTeacher = _mapper.Map<List<TeacherDTO>>(_userDAO.GetTeachersBySchoolId(schoolId));
            foreach (var item in listTeacher)
            {
                item.Subjects = _mapper.Map<List<SubjectOfTeacherDTO>>(_subjectDAO.SubjectOfTeacher(item.Id));
            }
            return listTeacher;
        }

        public TeacherDTO? AddTeacherWithSubject(TeacherDTO teacher, int schoolId)
        {
            try
            {
                var uemail = _userDAO.GetUserByEmail(teacher.Email);
                if (uemail != null)
                {
                    if (uemail.DeleteAt != null)
                    {
                        uemail.DeleteAt = null;
                        uemail.SchoolId = schoolId;
                        _userDAO.UpdateTeacher(uemail);
                        return _mapper.Map<TeacherDTO>(uemail);
                    }
                    else
                    {
                        throw new Exception("Email này đã tồn tại!!");
                    }
                }
                else
                {
                    int id = _userDAO.AddTeacher(_mapper.Map<User>(teacher), schoolId);
                    List<SubjectTeacherDetail> list = new List<SubjectTeacherDetail>();
                    if (teacher.Subjects.Count > 0)
                    {
                        foreach (var item1 in teacher.Subjects)
                        {
                            list.Add(new SubjectTeacherDetail
                            {
                                SubjectId = _subjectDAO.GetSubjectByNameAndGrade(item1.SubjectName, item1.Grade, schoolId),
                                TeacherId = id
                            });
                        }
                        _subjectDAO.SaveSubjectOfTeacher(list);
                    }
                    _roleDAO.AddRoleOfUser(id, (int)RoleOfUser.Teacher);
                    return default;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<TeacherDTO?> AddTeacherWithSubject(List<TeacherDTO> teacher, int schoolId)
        {
            List<SubjectTeacherDetail> list = new List<SubjectTeacherDetail>();
            List<TeacherDTO?> teachers = new List<TeacherDTO?>();
            teacher.ForEach(x =>
            {
                var uemail = _userDAO.GetUserByEmail(x.Email);
                if (uemail != null)
                {
                    teachers.Add(x);
                }
            });
            if (teachers.Count == 0)
            {
                foreach (var item in teacher)
                {
                    item.Subjects.ForEach(x =>
                    {
                        if (_subjectDAO.IsSujectExistInSchool(x.SubjectName.ToLower(), x.Grade, schoolId) == false)
                        {
                            throw new Exception($"Môn học này không tồn tại trong trường: {x.SubjectName} của khối {x.Grade}");
                        }
                    });

                    int id = _userDAO.AddTeacher(_mapper.Map<User>(item), schoolId);

                    if (item.Subjects.Count > 0)
                    {
                        foreach (var item1 in item.Subjects)
                        {
                            list.Add(new SubjectTeacherDetail
                            {
                                SubjectId = _subjectDAO.GetSubjectByNameAndGrade(item1.SubjectName, item1.Grade, schoolId),
                                TeacherId = id
                            });
                        }
                        _subjectDAO.SaveSubjectOfTeacher(list);
                    }
                    list.Clear();
                    _roleDAO.AddRoleOfUser(id, (int)RoleOfUser.Teacher);
                }
            }
            else
            {
                foreach (var item in teacher)
                {
                    item.Subjects.ForEach(x =>
                    {
                        if (_subjectDAO.IsSujectExistInSchool(x.SubjectName.ToLower(), x.Grade, schoolId) == false)
                        {
                            throw new Exception($"Môn học này không tồn tại trong trường: {x.SubjectName} của khối {x.Grade}");
                        }
                    });
                    if (!teachers.Contains(item))
                    {
                        int id = _userDAO.AddTeacher(_mapper.Map<User>(item), schoolId);

                        if (item.Subjects.Count > 0)
                        {
                            foreach (var item1 in item.Subjects)
                            {
                                list.Add(new SubjectTeacherDetail
                                {
                                    SubjectId = _subjectDAO.GetSubjectByNameAndGrade(item1.SubjectName, item1.Grade, schoolId),
                                    TeacherId = id
                                });
                            }
                            _subjectDAO.SaveSubjectOfTeacher(list);
                        }
                        list.Clear();
                        _roleDAO.AddRoleOfUser(id, (int)RoleOfUser.Teacher);
                    }
                    else
                    {
                        var uemail = _userDAO.GetUserByEmail(item.Email);
                        if (uemail != null)
                        {
                            if (uemail.DeleteAt != null)
                            {
                                uemail.DeleteAt = null;
                                uemail.SchoolId = schoolId;
                                _userDAO.UpdateTeacher(uemail);
                                teachers.Remove(item);
                            }
                        }
                    }
                }
            }
            return teachers;
        }

        public void UpdateTeacher(TeacherDTO teacher, int schoolId)
        {
            if (teacher.Subjects.Any())
            {
                _subjectDAO.DeleteSubjectOfTeacher(teacher.Id);
                List<SubjectTeacherDetail> list = new List<SubjectTeacherDetail>();
                foreach (var item1 in teacher.Subjects)
                {
                    list.Add(new SubjectTeacherDetail
                    {
                        SubjectId = _subjectDAO.GetSubjectByNameAndGrade(item1.SubjectName, item1.Grade, schoolId),
                        TeacherId = teacher.Id
                    });
                }
                _subjectDAO.SaveSubjectOfTeacher(list);
            }
            else
            {
                _subjectDAO.DeleteSubjectOfTeacher(teacher.Id);
            }
            _userDAO.UpdateTeacher(_mapper.Map<User>(teacher));
        }

        public void UpdateTeacher(List<TeacherDTO> teacher, int schoolId)
        {
            foreach (var item in teacher)
            {
                _userDAO.UpdateTeacher(_mapper.Map<User>(item));
            }
        }

        public void DeleteTeacherWithSubject(int teacherId)
        {
            _userDAO.DeleteTeacher(teacherId);
        }

        public void DeleteTeacherWithSubject(List<int> teacherId)
        {
            foreach (var item in teacherId)
            {
                _userDAO.DeleteTeacher(item);
            }
        }

        public void AddRoleToUser(int userId, RoleOfUser role)
        {
            try
            {
                _roleDAO.AddRoleOfUser(userId, (int)role);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void ConnectGmail(int userId, string gmail)
        {
            try
            {
                var tmp = _userDAO.GetUserById(userId);
                if (tmp == null)
                {
                    throw new Exception("User không tồn tại!!!");
                }
                else
                {
                    if (_userDAO.IsGmailExist(gmail))
                    {
                        throw new Exception("Gmail đã tồn tại");
                    }
                    else
                    {
                        tmp.Gmail = gmail;
                        _userDAO.UpdateGmailUser(tmp);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void DisconnectGmail(int userId, string gmail)
        {
            try
            {
                var tmp = _userDAO.GetUserById(userId);
                if (tmp == null)
                {
                    throw new Exception("User không tồn tại!!!");
                }
                else
                {
                    if (tmp.Email.Equals(gmail))
                    {
                        tmp.Gmail = null;
                        _userDAO.UpdateGmailUser(tmp);
                    }
                    else
                    {
                        throw new Exception($"Gmail {gmail} không được kết nối với tài khoản này");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}