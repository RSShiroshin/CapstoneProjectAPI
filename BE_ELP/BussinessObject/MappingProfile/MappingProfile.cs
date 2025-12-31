using AutoMapper;
using ELP_BussinessLogic.DTOs.ClassesDTOs;
using ELP_BussinessLogic.DTOs.DepartmentDTOs;
using ELP_BussinessLogic.DTOs.LessonDTOs;
using ELP_BussinessLogic.DTOs.NotificationDTOs;
using ELP_BussinessLogic.DTOs.PlanDTOs;
using ELP_BussinessLogic.DTOs.ProvinceAndDistrictDTOs;
using ELP_BussinessLogic.DTOs.RoleDTOs;
using ELP_BussinessLogic.DTOs.SchoolDTOs;
using ELP_BussinessLogic.DTOs.SemesterDTOs;
using ELP_BussinessLogic.DTOs.SessionDTOs;
using ELP_BussinessLogic.DTOs.SubjectDTOs;
using ELP_BussinessLogic.DTOs.TeachingInforDTOs;
using ELP_BussinessLogic.DTOs.UserDTOs;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.MappingProfile
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Notification
            CreateMap<Notification, NotificationDTO>().ReverseMap();

            //SemesterDTOs
            CreateMap<SchoolYear, ListSemesterDTO>()
                .ForPath(dest => dest.name, opt => opt.MapFrom(src => src.SchoolYearName))
                .ReverseMap();
            CreateMap<SchoolYear, CreateSemesterDTO>()
                .ForPath(dest => dest.Name, opt => opt.MapFrom(src => src.SchoolYearName))
                .ReverseMap();

            //SessionDTOs
            CreateMap<Session, SessionDetailDTO>()
                .ForMember(dest => dest.session, opt => opt.MapFrom(src => src.SessionNumber))
                .ForPath(dest => dest.subjectId, opt => opt.MapFrom(src => src.TeachingInformation.Subject.Id))
                .ForPath(dest => dest.subject, opt => opt.MapFrom(src => src.TeachingInformation.Subject.SubjectName))
                .ForPath(dest => dest.teacherId, opt => opt.MapFrom(src => src.TeachingInformation.Teacher.Id))
                .ForPath(dest => dest.teacher, opt => opt.MapFrom(src => src.TeachingInformation.Teacher.Fullname))
                .ForPath(dest => dest.repeat, opt => opt.MapFrom(src => src.Repeat.RepeatGap))
                .ForPath(dest => dest.isNew, opt => opt.MapFrom(src => 0))
                .ReverseMap();
            CreateMap<Session, SessionHompageDTO>()
                .ForPath(dest => dest.SubjectId, opt => opt.MapFrom(src => src.TeachingInformation.SubjectId))
                .ForPath(dest => dest.SubjectName, opt => opt.MapFrom(src => src.TeachingInformation.Subject.SubjectName))
                .ForPath(dest => dest.ClassName, opt => opt.MapFrom(src => src.TeachingInformation.Class.ClassName))
                .ForPath(dest => dest.SessionNumber, opt => opt.MapFrom(src => src.SessionNumber))
                .ReverseMap();

            //ClassDTOs
            CreateMap<Class, ClassDTO>()
                .ForPath(dest => dest.HomeroomTeacher.Id, opt => opt.MapFrom(src => src.HomeroomTeacher.Id))
                .ForPath(dest => dest.HomeroomTeacher.Fullname, opt => opt.MapFrom(src => src.HomeroomTeacher.Fullname))
                .ReverseMap();

            //TeachingInforDTOs
            CreateMap<TeachingInformation, AddTeachingInforDTO>()
                .ForMember(dest => dest.SemesterId, opt => opt.MapFrom(src => src.SchoolYearId))
                .ReverseMap();
            CreateMap<TeachingInformation, ListTeachingInforDTO>()
                .ForMember(dest => dest.teacherId, opt => opt.MapFrom(src => src.TeacherId))
                .ForPath(dest => dest.name, opt => opt.MapFrom(src => src.Teacher.Fullname))
                .ForPath(dest => dest.subject, opt => opt.MapFrom(src => src.Subject.SubjectName))
                .ForPath(dest => dest.subjectId, opt => opt.MapFrom(src => src.SubjectId))
                .ReverseMap();

            //SchoolDTOs
            CreateMap<School, ViewListSchoolDTO>()
             .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
             .ForMember(dest => dest.SchoolName, otp => otp.MapFrom(src => src.SchoolName))
             .ForMember(dest => dest.ProvinceName, otp => otp.MapFrom(src => src.ProvinceCodeNavigation.ProvinceName));

            CreateMap<School, DetailSchoolDTO>()
              .ForMember(dest => dest.SchoolName, otp => otp.MapFrom(src => src.SchoolName))
              .ForMember(dest => dest.Address, otp => otp.MapFrom(src => src.DetailAddress + ", " + src.DistrictCodeNavigation.DistrictName + ", " + src.ProvinceCodeNavigation.ProvinceName));

            CreateMap<School, PrincipalViewDetailSchool>()
              .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
              .ForMember(dest => dest.SchoolName, otp => otp.MapFrom(src => src.SchoolName))
              .ForMember(dest => dest.DistrictName, otp => otp.MapFrom(src => src.DistrictCodeNavigation.DistrictName))
              .ForMember(dest => dest.ProvinceName, otp => otp.MapFrom(src => src.ProvinceCodeNavigation.ProvinceName))
              .ForMember(dest => dest.DetailAddress, otp => otp.MapFrom(src => src.DetailAddress));

            CreateMap<School, AddSchoolDTO>()
              .ForMember(dest => dest.SchoolName, otp => otp.MapFrom(src => src.SchoolName))
              .ForMember(dest => dest.ProvinceCode, otp => otp.MapFrom(src => src.ProvinceCode))
              .ForMember(dest => dest.DistrictCode, otp => otp.MapFrom(src => src.DistrictCode))
              .ForMember(dest => dest.DetailAddress, otp => otp.MapFrom(src => src.DetailAddress))
              .ForMember(dest => dest.SchoolLevel, otp => otp.MapFrom(src => src.SchoolLevel))
              .ForMember(dest => dest.CreateAt, otp => otp.MapFrom(src => src.CreateAt))
              .ReverseMap();

            CreateMap<School, UpdateSchoolDTO>()
              .ForMember(dest => dest.SchoolName, otp => otp.MapFrom(src => src.SchoolName))
              .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
              .ForMember(dest => dest.ProvinceCode, otp => otp.MapFrom(src => src.ProvinceCode))
              .ForMember(dest => dest.DistrictCode, otp => otp.MapFrom(src => src.DistrictCode))
              .ForMember(dest => dest.DetailAddress, otp => otp.MapFrom(src => src.DetailAddress))
              .ForMember(dest => dest.SchoolLevel, otp => otp.MapFrom(src => src.SchoolLevel))
              .ForMember(dest => dest.UpdateAt, otp => otp.MapFrom(src => src.UpdateAt))
              .ReverseMap();

            CreateMap<School, GetGradeBySchoolLevelDTO>()
                .ForPath(dest => dest.SchoolLevel, opt => opt.MapFrom(src => src.SchoolLevel));

            //DepartmentDTOs
            CreateMap<Department, DepartmentDTO>().ReverseMap();
            CreateMap<Department, SelectDepartmentDTO>().ReverseMap();
            CreateMap<Department, DetailDepartmentDTO>()
                .ForMember(dest => dest.HeadOfDepartmentName, otp => otp.MapFrom(src => src.HeadOfDepartment.Fullname));
            CreateMap<Department, AddDepartmentDTO>().ReverseMap();
            CreateMap<Department, UpdateDepartmentDTO>().ReverseMap();

            //SubjectDTOs
            CreateMap<Subject, SelectSubjectDTO>().ReverseMap();

            CreateMap<Subject, DepartmentSubjectDTO>().ReverseMap();

            CreateMap<Subject, SubjectInOverallProgram>().ReverseMap();

            CreateMap<Subject, ViewListSubjectDTO>()
              //.ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
              .ForMember(dest => dest.SubjectName, otp => otp.MapFrom(src => src.SubjectName));

            CreateMap<Subject, AddSubjectDTO>()
             .ForMember(dest => dest.SubjectName, otp => otp.MapFrom(src => src.SubjectName))
             .ForMember(dest => dest.Grade, otp => otp.MapFrom(src => src.Grade))
             .ForMember(dest => dest.DepartmentId, otp => otp.MapFrom(src => src.DepartmentId))
             .ReverseMap();

            CreateMap<Subject, ViewListGradeDTO>()
              .ForMember(dest => dest.GradeName, otp => otp.MapFrom(src => src.Grade));

            CreateMap<SubjectTeacherDetail, ViewSubjectsDTO>()
                .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.SubjectId))
                .ForMember(dest => dest.SubjectName, otp => otp.MapFrom(src => src.Subject.SubjectName))
                .ForMember(dest => dest.Grade, otp => otp.MapFrom(src => src.Subject.Grade));
            CreateMap<SubjectTeacherDetail, SelectTeacherDTO>()
                .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.TeacherId))
                .ForMember(dest => dest.Fullname, otp => otp.MapFrom(src => src.Teacher.Fullname));
            CreateMap<Subject, SubjectOfTeacherDTO>()
                .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
                .ForMember(dest => dest.SubjectName, otp => otp.MapFrom(src => src.SubjectName))
                .ForMember(dest => dest.Grade, otp => otp.MapFrom(src => src.Grade));
            CreateMap<Subject, SelectSubjectDTO>()
                .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
                .ForMember(dest => dest.SubjectName, otp => otp.MapFrom(src => src.SubjectName));

            //SubjectOverallDTO
            CreateMap<SubjectInOverallProgram, SubjectOverallDTO>().ReverseMap();

            CreateMap<SubjectInOverallProgram, SelectSubjectDTO>()
                .ReverseMap();
            //UserDTOs

            CreateMap<User, SelectTeacherDTO>().ReverseMap();

            CreateMap<User, AddPrincipalDTO>()
              .ForMember(dest => dest.PrincipalName, otp => otp.MapFrom(src => src.Fullname))
              .ForMember(dest => dest.Email, otp => otp.MapFrom(src => src.Email))
              .ForMember(dest => dest.Gender, otp => otp.MapFrom(src => src.Gender))
              .ForMember(dest => dest.Dob, otp => otp.MapFrom(src => src.Dob))
              .ForMember(dest => dest.AcademicLevel, otp => otp.MapFrom(src => src.AcademicLevel))
              .ForMember(dest => dest.PhoneNumber, otp => otp.MapFrom(src => src.PhoneNumber))
              .ForMember(dest => dest.CreateAt, otp => otp.MapFrom(src => src.CreateAt))
              .ForMember(dest => dest.SchoolId, otp => otp.MapFrom(src => src.SchoolId))
              .ReverseMap();

            CreateMap<User, UpdatePrincipalDTO>()
              .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
              .ForMember(dest => dest.PrincipalName, otp => otp.MapFrom(src => src.Fullname))
              .ForMember(dest => dest.Email, otp => otp.MapFrom(src => src.Email))
              .ForMember(dest => dest.Gender, otp => otp.MapFrom(src => src.Gender))
              .ForMember(dest => dest.Dob, otp => otp.MapFrom(src => src.Dob))
              .ForMember(dest => dest.AcademicLevel, otp => otp.MapFrom(src => src.AcademicLevel))
              .ForMember(dest => dest.PhoneNumber, otp => otp.MapFrom(src => src.PhoneNumber))
              .ForMember(dest => dest.UpdateAt, otp => otp.MapFrom(src => src.UpdateAt))
              .ReverseMap();
            CreateMap<User, TeacherDTO>()
               .ForMember(dest => dest.Dob, otp => otp.MapFrom(src => src.Dob))
               .ForMember(dest => dest.AcademicLevel, otp => otp.MapFrom(src => src.AcademicLevel)).ReverseMap();

            CreateMap<User, UserDTO>()
                .ReverseMap();
            //PlanDTOs
            CreateMap<LessonPlan, TeacherViewLessonsDTO>()
            .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
            .ForMember(dest => dest.LessonName, otp => otp.MapFrom(src => src.Lesson.LessonName));

            CreateMap<LessonPlan, LessonPlanDTO>().ReverseMap();
            CreateMap<SubjectPlan, SubjectPlanDTO>().ReverseMap();
            CreateMap<DepartmentPlan, DepartmentPlanDTO>().ReverseMap();
            CreateMap<DepartmentSubjectPlan, DepartmentSubjectPlanDTO>().ReverseMap();
            //LessonDTOs
            CreateMap<Lesson, ViewLessonOfSubjectDTO>()
             .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
             .ForMember(dest => dest.LessonName, otp => otp.MapFrom(src => src.LessonName));

            CreateMap<Lesson, TeacherViewLessonsDTO>()
             .ForMember(dest => dest.Id, otp => otp.MapFrom(src => src.Id))
             .ForMember(dest => dest.LessonName, otp => otp.MapFrom(src => src.LessonName));

            CreateMap<Lesson, LessonDTO>().ReverseMap();

            //ProvinceAndDistrictDTOs
            CreateMap<Province, ListProvincesDTO>()
             .ForMember(dest => dest.Id, otp => otp.MapFrom(src => int.Parse(src.ProvinceCode)))
             .ForMember(dest => dest.ProvinceCode, otp => otp.MapFrom(src => src.ProvinceCode.Trim()))
             .ForMember(dest => dest.ProvinceName, otp => otp.MapFrom(src => src.ProvinceName));

            CreateMap<District, ListDistrictByProvinceIdDTO>()
              .ForMember(dest => dest.Id, otp => otp.MapFrom(src => int.Parse(src.DistrictCode)))
              .ForMember(dest => dest.DistrictCode, otp => otp.MapFrom(src => src.DistrictCode.Trim()))
              .ForMember(dest => dest.DistrictName, otp => otp.MapFrom(src => src.DistrictName));
            //RoleDTOs
            CreateMap<Role, RoleDTO>().ReverseMap();

            CreateMap<UserRole, AddRoleForPrincipalDTO>()
              .ForMember(dest => dest.UserId, otp => otp.MapFrom(src => src.UserId))
              .ForMember(dest => dest.RoleId, otp => otp.MapFrom(src => src.RoleId))
              .ReverseMap();
        }
    }
}