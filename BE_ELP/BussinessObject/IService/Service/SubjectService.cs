using AutoMapper;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class SubjectService : ISubjectService
    {
        public SubjectDAO subjectDAO;
        public SubjectInOverallProgramDAO subjectOverallDAO;
        public SchoolDAO schoolDAO;
        private IMapper mapper;

        public SubjectService(SubjectDAO subjectDAO, SubjectInOverallProgramDAO subjectOverallDAO, SchoolDAO schoolDAO, IMapper mapper)
        {
            this.subjectDAO = subjectDAO;
            this.subjectOverallDAO = subjectOverallDAO;
            this.schoolDAO = schoolDAO;
            this.mapper = mapper;
        }

        public void AddSubject(Subject s)
        {
            try
            {
                subjectDAO.SaveSubject(s);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DisableSubject(Subject s)
        {
            try
            {
                subjectDAO.DeleteSubject(s);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public List<Subject> GetAllSubjectOfSchool(int schoolId)
        {
            List<Subject> subjects = new List<Subject>();
            try
            {
                subjects = subjectDAO.GetSubjectOfSchoolToSelect(schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return subjects;
        }

        public List<SelectSubjectDTO> GetSubjectsNotInSchool(int schoolId)
        {
            try
            {
                School curSchool = schoolDAO.GetSchool(schoolId);
                List<int> listGradeOfSchool = new List<int>();
                switch (curSchool.SchoolLevel)
                {
                    case 1: listGradeOfSchool = new List<int> { 1, 2, 3, 4, 5 }; break;
                    case 2: listGradeOfSchool = new List<int> { 6, 7, 8, 9 }; break;
                    case 3: listGradeOfSchool = new List<int> { 10, 11, 12 }; break;
                }
                List<Subject> subjectsOverall = mapper.Map<List<Subject>>(subjectOverallDAO.GetAllSubjectByLevel(curSchool.SchoolLevel));
                List<Subject> subjectsOfSchool = subjectDAO.GetSubjectOfSchoolToSelect(schoolId);
                List<string> subjectNamesInSchool = subjectsOfSchool.GroupBy(s => s.SubjectName).Select(s => s.First().SubjectName.Trim().ToLower()).ToList();

                // Lấy danh sách các môn học chưa tồn tại trong trường
                List<Subject> subjectsNotInSchool = subjectsOverall
                    .Where(s => !subjectNamesInSchool.Contains(s.SubjectName.Trim().ToLower()))
                    .GroupBy(s => s.SubjectName)
                    .Select(g => g.First())
                    .ToList();

                // Lấy danh sách các môn học bị thiếu trong trường
                List<Subject> missingSubjects = subjectsOverall
                    .Where(s => subjectNamesInSchool.Contains(s.SubjectName.Trim().ToLower()) &&
                                subjectsOverall.Count(x => x.SubjectName.Trim().ToLower() == s.SubjectName.Trim().ToLower()) >
                                subjectsOfSchool
                                    .Distinct()
                                    .Count(x => x.SubjectName.Trim().ToLower() == s.SubjectName.Trim().ToLower() &&
                                                listGradeOfSchool.Contains(x.Grade)))
                    .ToList();

                // Tạo danh sách cuối cùng, chỉ chứa một đối tượng đại diện cho mỗi môn bị thiếu
                List<SelectSubjectDTO> result = new List<SelectSubjectDTO>();

                // Sử dụng Dictionary để lọc và giữ lại chỉ một môn học duy nhất cho mỗi tên môn
                Dictionary<string, Subject> uniqueSubjects = new Dictionary<string, Subject>();

                foreach (var missingSubject in missingSubjects)
                {
                    // Kiểm tra xem môn bị thiếu đã được thêm vào danh sách cuối cùng chưa
                    if (!uniqueSubjects.ContainsKey(missingSubject.SubjectName))
                    {
                        uniqueSubjects.Add(missingSubject.SubjectName, missingSubject);
                    }
                }

                // Thêm danh sách các môn bị thiếu duy nhất vào danh sách kết quả
                foreach (var subject in uniqueSubjects.Values)
                {
                    result.Add(mapper.Map<SelectSubjectDTO>(subject));
                }

                // Thêm danh sách các môn chưa tồn tại vào danh sách cuối cùng
                result.AddRange(mapper.Map<List<SelectSubjectDTO>>(subjectsNotInSchool));

                return result;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public List<SubjectOfTeacherDTO> GetSubjectsOfSchoolToSelect(int schoolId)
        {
            List<SubjectOfTeacherDTO> subjects = new List<SubjectOfTeacherDTO>();
            subjects = mapper.Map<List<SubjectOfTeacherDTO>>(subjectDAO.GetSubjectOfSchoolToSelect(schoolId));
            return subjects;
        }

        public Subject GetSubjectById(int subjectId)
        {
            Subject s = new Subject();
            try
            {
                s = subjectDAO.GetSubject(subjectId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return s;
        }

        public int TotalSubject(int schoolId)
        {
            int totalSubject = 0;
            try
            {
                totalSubject = subjectDAO.TotalSubject(schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return totalSubject;
        }

        public List<Subject> GetAllGradeOfSchool(int schoolId)
        {
            List<Subject> grades = new List<Subject>();
            try
            {
                grades = subjectDAO.GetGradeOfSchool(schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return grades;
        }

        public int GetSubjectByNameAndGrade(string subjectName, int grade, int schoolId)
        {
            int subjectId = 0;
            try
            {
                subjectId = subjectDAO.GetSubjectByNameAndGrade(subjectName, grade, schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return subjectId;
        }

        public List<Subject> TeacherGetSubject(int schoolId, int userId)
        {
            List<Subject> list = new List<Subject>();
            try
            {
                list = subjectDAO.TeacherGetSubject(userId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return list;
        }

        public List<SubjectTeacherDetail> TeacherGetListGradeOfSubject(int schoolId, int userId, string subjectName)
        {
            List<SubjectTeacherDetail> list = new List<SubjectTeacherDetail>();
            try
            {
                list = subjectDAO.TeacherGetListGradeOfSubject(schoolId, userId, subjectName);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return list;
        }

        public void DeleteSubjectByName(int schoolId, string subjectName)
        {
            try
            {
                subjectDAO.DeleteSubjectByName(schoolId, subjectName);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void SaveListSubjectOfSchool(int schoolId, List<string> subjectNames)
        {
            try
            {
                subjectDAO.SaveListSubjectOfSchool(schoolId, subjectNames);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public List<Subject> GetListSubjectByGrade(int grade, int schoolId)
        {
            List<Subject> list = new List<Subject>();
            try
            {
                list = subjectDAO.GetListSubjectByGrade(grade, schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return list;
        }

        public void SaveListSubject(int schoolId, List<string> subjects)
        {
            try
            {
                subjectDAO.SaveListSubject(schoolId, subjects);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}