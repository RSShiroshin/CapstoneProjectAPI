using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService
{
    public interface ISubjectService
    {
        int TotalSubject(int schoolId);

        List<Subject> GetAllSubjectOfSchool(int schoolId);

        List<SubjectOfTeacherDTO> GetSubjectsOfSchoolToSelect(int schoolId);

        Subject GetSubjectById(int subjectId);

        void DisableSubject(Subject s);

        void DeleteSubjectByName(int schoolId, string subjectName);

        void AddSubject(Subject s);

        void SaveListSubject(int schoolId, List<string> subjects);

        void SaveListSubjectOfSchool(int schoolId, List<string> subjectNames);

        List<Subject> GetAllGradeOfSchool(int schoolId);

        int GetSubjectByNameAndGrade(string subjectName, int grade, int schoolId);

        List<Subject> TeacherGetSubject(int schoolId, int userId);

        List<SubjectTeacherDetail> TeacherGetListGradeOfSubject(int schoolId, int userId, string subjectName);

        List<Subject> GetListSubjectByGrade(int grade, int schoolId);

        List<SelectSubjectDTO> GetSubjectsNotInSchool(int schoolId);
    }
}