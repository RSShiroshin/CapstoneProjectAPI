using AutoMapper;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class SubjectOverallService : ISubjectOverall
    {
        private readonly SubjectInOverallProgramDAO _subject;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public SubjectOverallService(SubjectInOverallProgramDAO subject, IMapper mapper, INotificationService notificationService)
        {
            _subject = subject;
            _mapper = mapper;
            _notificationService = notificationService;
        }

        public void AddSubjectOverall(SubjectOverallDTO subjectInOverallProgram)
        {
            _subject.AddSubjectInOverallProgram(_mapper.Map<SubjectInOverallProgram>(subjectInOverallProgram));
            _notificationService.SendNotifyForAllSchoolInSystem($"Có 1 môn học mới đã được thêm vào hệ thống: {subjectInOverallProgram.SubjectName}");
        }

        public void AddSubjectOverall(List<SubjectOverallDTO> subjectInOverallProgram)
        {
            _subject.AddSubjectInOverallProgram(_mapper.Map<List<SubjectInOverallProgram>>(subjectInOverallProgram));
            string subject = "";
            subjectInOverallProgram.ForEach(x =>
            {
                subject += x.SubjectName + " " + x.Grade + ", ";
            });
            _notificationService.SendNotifyForAllSchoolInSystem($"Có 1 môn học mới đã được thêm vào hệ thống: {subject}");
        }

        public void DeleteAll()
        {
            _subject.DeleteAll();
        }

        public void DeleteSubjectOverall(int id)
        {
            _notificationService.SendNotifyForAllSchoolInSystem($"Có 1 môn học đã bị xóa khỏi hệ thống: {_subject.GetSubjectInOverallProgram(id).SubjectName}");
            _subject.DeleteSubjectInOverallProgram(id);
        }

        public List<SubjectOverallDTO> GetAllSubjectByLevel(int level)
        {
            return _mapper.Map<List<SubjectOverallDTO>>(_subject.GetAllSubjectByLevel(level));
        }

        public List<SubjectOverallDTO> GetComplusorySubjectByLevel(int level)
        {
            return _mapper.Map<List<SubjectOverallDTO>>(_subject.GetComplusorySubjectByLevel(level));
        }

        public List<SubjectOverallDTO> GetNonComplusorySubjectByLevel(int level)
        {
            return _mapper.Map<List<SubjectOverallDTO>>(_subject.GetNonComplusorySubjectByLevel(level));
        }
    }
}