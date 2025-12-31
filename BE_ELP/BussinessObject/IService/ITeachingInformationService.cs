using ELP_BussinessLogic.DTOs.TeachingInforDTOs;
using ELP_BussinessLogic.DTOs.UserDTOs;

namespace ELP_BussinessLogic.IService
{
    public interface ITeachingInformationService
    {
        void AssignTeacherToSubjectOfClassInSemester(AddTeachingInforDTO request);

        bool CheckIfTeacherHaveSessionLeft(AddTeachingInforDTO teachingInfor);

        List<SelectTeacherDTO> GetListTeacherTeachingByCLassId(int classId);

        List<SelectTeacherDTO> GetListTeacherTeachingBySubject(int subjectId);

        List<ListTeachingInforDTO> GetListTeachingInforOfClassInSemester(int classId, int semesterId, DateTime weekStartDate, DateTime weekEndDate);
    }
}