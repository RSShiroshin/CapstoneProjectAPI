using AutoMapper;
using ELP_BussinessLogic.DTOs.DepartmentDTOs;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_BussinessLogic.DTOs.UserDTOs;
using ELP_BussinessLogic.Utility;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class DepartmentService : IDepartmentService
    {
        private DepartmentDAO departmentDAO;
        private SchoolDAO schoolDAO;
        private SubjectDAO subjectDAO;
        private RoleDAO roleDAO;
        private IMapper mapper;

        public DepartmentService(DepartmentDAO departmentDAO, SchoolDAO schoolDAO, SubjectDAO subjectDAO, RoleDAO roleDAO, IMapper mapper)
        {
            this.departmentDAO = departmentDAO;
            this.schoolDAO = schoolDAO;
            this.subjectDAO = subjectDAO;
            this.roleDAO = roleDAO;
            this.mapper = mapper;
        }

        public DetailDepartmentDTO GetDetailDepartmentById(int id)
        {
            try
            {
                DetailDepartmentDTO department = new DetailDepartmentDTO();
                department = mapper.Map<DetailDepartmentDTO>(departmentDAO.GetDepartmentById(id));
                department.Subjects = mapper.Map<List<SelectSubjectDTO>>(departmentDAO.GetSubjectsByDepartmentId(id));
                department.Members = mapper.Map<List<SelectTeacherDTO>>(departmentDAO.GetTeacherOfDepartment(id));

                return department;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DepartmentDTO GetDetailDepartmentByHodId(int headOfDepartmentId)
        {
            try
            {
                Department department = departmentDAO.GetDepartmentByHodId(headOfDepartmentId);
                if (department == null)
                {
                    throw new Exception("This User is currently not head of any department");
                }
                DepartmentDTO departmentDto = mapper.Map<DepartmentDTO>(department);
                DepartmentDTO tmp = GetDepartmentHeadAndSubjects(departmentDto);
                departmentDto.Members = mapper.Map<List<TeacherDTO>>(departmentDAO.GetTeacherOfDepartment(department.Id));
                foreach (var item in departmentDto.Members)
                {
                    item.Subjects = mapper.Map<List<SubjectOfTeacherDTO>>(subjectDAO.TeacherGetSubject(item.Id));
                }
                departmentDto.Subjects = tmp.Subjects;
                return departmentDto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public SelectDepartmentDTO GetSelectDepartmentByHodId(int headOfDepartmentId)
        {
            try
            {
                Department department = departmentDAO.GetDepartmentByHodId(headOfDepartmentId);
                if (department == null)
                {
                    throw new Exception("This User is currently not head of any department");
                }
                SelectDepartmentDTO departmentDto = mapper.Map<SelectDepartmentDTO>(department);
                return departmentDto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool CheckHoDInOtherDepartment(int headOfDepartmentId)
        {
            try
            {
                Department department = departmentDAO.GetDepartmentByHodId(headOfDepartmentId);
                if (department != null)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool CheckHoDInOtherDepartment(int headOfDepartmentId, int departmentId)
        {
            try
            {
                Department department = departmentDAO.GetOtherDepartmentByHodId(headOfDepartmentId, departmentId);
                if (department != null)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool CheckIfUserIsPrincipal(int userId)
        {
            try
            {
                List<UserRole> currentUserRoles = roleDAO.GetUserRoleByUserId(userId);
                foreach (UserRole userRole in currentUserRoles)
                {
                    if (userRole.RoleId == (int)RoleOfUser.Principal)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<SubjectGradeDTO> GetSubjectsOfDepartmentByHodId(int headOfDepartmentId)
        {
            try
            {
                Department department = departmentDAO.GetDepartmentByHodId(headOfDepartmentId);
                if (department == null)
                {
                    throw new Exception("This User is currently not head of any department");
                }
                List<SubjectGradeDTO> subjectGradeDTOs = new List<SubjectGradeDTO>();
                List<Subject> subjects = departmentDAO.GetSubjectsByDepartmentId(department.Id).OrderBy(o => o.SubjectName).ToList();
                List<string> subjectNames = departmentDAO.GetSubjectsByDepartmentIdGroupByName(department.Id)
                    .Select(o => o.SubjectName)
                    .ToList();
                foreach (var subjectName in subjectNames)
                {
                    List<Subject> tmpList = subjects.Where(o => o.SubjectName == subjectName).ToList();
                    List<GradeOfSubjectDTO> gradeOfSubjectList = new List<GradeOfSubjectDTO>();
                    foreach (var subject in tmpList)
                    {
                        GradeOfSubjectDTO gradeOfSubject = new GradeOfSubjectDTO
                        {
                            SubjectId = subject.Id,
                            TotalNumberOfSession = subject.TotalNumberOfSession,
                            Grade = subject.Grade
                        };
                        gradeOfSubjectList.Add(gradeOfSubject);
                    }
                    SubjectGradeDTO subjectGrade = new SubjectGradeDTO
                    {
                        SubjectName = subjectName
                    };
                    subjectGrade.Grades = gradeOfSubjectList;
                    subjectGradeDTOs.Add(subjectGrade);
                }

                return subjectGradeDTOs;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DepartmentDTO GetDepartmentByName(string departmentName)
        {
            try
            {
                DepartmentDTO department = new DepartmentDTO();
                department = mapper.Map<DepartmentDTO>(departmentDAO.GetDepartmentByName(departmentName));

                return department;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DepartmentDTO GetDepartmentHeadAndSubjects(DepartmentDTO dto)
        {
            try
            {
                List<DepartmentSubjectDTO> departmentSubjectDTO = mapper.Map<List<DepartmentSubjectDTO>>(departmentDAO.GetSubjectsByDepartmentId(dto.Id));
                dto.Subjects = departmentSubjectDTO;

                return dto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<DepartmentDTO> GetListDepartmentBySchoolId(int id)
        {
            try
            {
                List<Department> departments = departmentDAO.GetListDepartmentBySchoolId(id).OrderBy(o => o.DepartmentName).ToList();
                List<DepartmentDTO> dtos = mapper.Map<List<DepartmentDTO>>(departments);
                foreach (DepartmentDTO departmentDTO in dtos)
                {
                    DepartmentDTO tmp = GetDepartmentHeadAndSubjects(departmentDTO);
                    departmentDTO.Subjects = tmp.Subjects;
                }

                return dtos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void CreateDepartment(AddDepartmentDTO o)
        {
            try
            {
                if (departmentDAO.GetDepartmentByNameIncludeDisable(o.DepartmentName) == null)
                {
                    Department newDepartment = mapper.Map<Department>(o);
                    departmentDAO.CreateDepartment(newDepartment);

                    List<UserRole> currentUserRoles = roleDAO.GetUserRoleByUserId(o.HeadOfDepartmentId);
                    if (currentUserRoles.FirstOrDefault(o => o.RoleId == (int)RoleOfUser.HeadOfDepartment) == null)
                    {
                        roleDAO.AddRoleOfUser(o.HeadOfDepartmentId, (int)RoleOfUser.HeadOfDepartment);
                    }

                    DepartmentDTO addedDepartment = mapper.Map<DepartmentDTO>(departmentDAO.GetDepartmentByName(o.DepartmentName));
                    //int schoolLevel = schoolDAO.GetSchool(o.SchoolId).SchoolLevel;
                    foreach (string subjectName in o.SubjectNames)
                    {
                        List<Subject> subjectsToAddToDepartment = subjectDAO.GetListSubjectOfSchoolByName(subjectName, o.SchoolId);
                        foreach (Subject subject in subjectsToAddToDepartment)
                        {
                            subjectDAO.AddSubjectToDepartment(subject.Id, addedDepartment.Id);
                        }
                    }
                }
                else
                {
                    Department disabledDepartment = departmentDAO.GetDepartmentByNameIncludeDisable(o.DepartmentName);
                    UpdateDepartmentDTO updateDepartment = mapper.Map<UpdateDepartmentDTO>(disabledDepartment);
                    updateDepartment.HeadOfDepartmentId = o.HeadOfDepartmentId;
                    updateDepartment.SubjectNames = o.SubjectNames;
                    UpdateDepartment(updateDepartment);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateDepartment(UpdateDepartmentDTO o)
        {
            try
            {
                Department updatedDepartment = departmentDAO.GetDepartmentById(o.Id);
                if (updatedDepartment != null)
                {
                    if (updatedDepartment.HeadOfDepartmentId != null)
                    {
                        if (departmentDAO.GetOtherDepartmentByHodId((int)updatedDepartment.HeadOfDepartmentId, updatedDepartment.Id) == null
                        && updatedDepartment.HeadOfDepartmentId != o.HeadOfDepartmentId)
                        {
                            roleDAO.RemoveRoleOfUser((int)updatedDepartment.HeadOfDepartmentId, (int)RoleOfUser.HeadOfDepartment);
                        }
                    }

                    List<UserRole> newHodRoles = roleDAO.GetUserRoleByUserId(o.HeadOfDepartmentId);
                    if (newHodRoles.FirstOrDefault(o => o.RoleId == (int)RoleOfUser.HeadOfDepartment) == null)
                    {
                        roleDAO.AddRoleOfUser(o.HeadOfDepartmentId, (int)RoleOfUser.HeadOfDepartment);
                    }

                    updatedDepartment.DepartmentName = o.DepartmentName;
                    updatedDepartment.HeadOfDepartmentId = o.HeadOfDepartmentId;
                    updatedDepartment.IsDisabled = false;
                    departmentDAO.UpdateDepartment(updatedDepartment);

                    //Bỏ hết list subject cũ trong department
                    subjectDAO.RemoveAllSubjectFromDepartment(updatedDepartment.Id);

                    //Add list Subject mới
                    foreach (string subjectName in o.SubjectNames)
                    {
                        List<Subject> subjectsToAddToDepartment = subjectDAO.GetListSubjectOfSchoolByName(subjectName, o.SchoolId);
                        foreach (Subject subject in subjectsToAddToDepartment)
                        {
                            subjectDAO.AddSubjectToDepartment(subject.Id, updatedDepartment.Id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void AssignTeacherToDepartment(int teacherId, int departmentId)
        {
            try
            {
                List<UserRole> currentUserRoles = roleDAO.GetUserRoleByUserId(teacherId);
                if (currentUserRoles.FirstOrDefault(o => o.RoleId == (int)RoleOfUser.HeadOfDepartment) == null)
                {
                    roleDAO.AddRoleOfUser(teacherId, (int)RoleOfUser.HeadOfDepartment);
                }
                Department currentDepartment = departmentDAO.GetDepartmentByHodId(teacherId);
                currentDepartment.HeadOfDepartmentId = null;
                departmentDAO.UpdateDepartment(currentDepartment);

                Department newDepartment = departmentDAO.GetDepartmentById(departmentId);
                newDepartment.HeadOfDepartmentId = teacherId;
                departmentDAO.UpdateDepartment(newDepartment);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteDepartment(int id)
        {
            try
            {
                Department deletedDepartment = departmentDAO.GetDepartmentById(id);
                if (deletedDepartment.HeadOfDepartmentId != null)
                {
                    if (departmentDAO.GetOtherDepartmentByHodId((int)deletedDepartment.HeadOfDepartmentId, deletedDepartment.Id) == null)
                    {
                        roleDAO.RemoveRoleOfUser((int)deletedDepartment.HeadOfDepartmentId, (int)RoleOfUser.HeadOfDepartment);
                    }
                }
                departmentDAO.DeleteDepartment(id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}