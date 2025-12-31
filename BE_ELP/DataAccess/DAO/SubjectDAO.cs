using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class SubjectDAO
    {
        public List<Subject> GetSubjectByDepartment(int departmentId)
        {
            var list = new List<Subject>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    list = context.Subjects.Where(x => x.DepartmentId == departmentId).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }

        public Subject? GetSubject(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Subjects.FirstOrDefault(a => a.Id == id && a.IsDisabled == false);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SaveSubject(Subject subject)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    subject.IsDisabled = false;
                    context.Subjects.Add(subject);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString());
            }
        }

        public void SaveListSubject(int schoolId, List<string> subjects)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var school = context.Schools.SingleOrDefault(x => x.Id == schoolId);
                    if (school == null)
                    {
                        throw new Exception("Not Found");
                    }

                    var grades = GetGradesForSchoolLevel(school.SchoolLevel);
                    List<SubjectInOverallProgram> listSubjectCompulsory = context.SubjectInOverallPrograms
                        .Where(x => x.isCompulsory == true)
                        .ToList();
                    var listFinal = new List<SubjectInOverallProgram>();
                    foreach (var subjectItem in listSubjectCompulsory)
                    {
                        foreach (var grade in grades)
                        {
                            if (subjectItem.Grade == grade)
                            {
                                listFinal.Add(subjectItem);
                            }
                        }
                    }

                    var compulsorySubjects = listFinal.GroupBy(x => new { x.SubjectName, x.TotalNumberSession })
                                 .Select(group => new
                                 {
                                     SubjectName = group.Key.SubjectName,
                                     TotalNumberSession = group.Key.TotalNumberSession,
                                     Count = group.Count()
                                 })
                                 .Where(x => x.Count > 1)
                                 .ToList();

                    var subjectList = new List<Subject>();
                    foreach (var subjectItem in compulsorySubjects)
                    {
                        foreach (var grade in grades)
                        {
                            try
                            {
                                var subject = new Subject();
                                subject.SubjectName = subjectItem.SubjectName;
                                subject.IsDisabled = false;
                                subject.SchoolId = schoolId;
                                subject.Grade = grade;
                                subject.TotalNumberOfSession = subjectItem.TotalNumberSession;
                                subjectList.Add(subject);
                            }
                            catch (Exception ex)
                            {
                                throw new Exception(ex.Message);
                            }
                        }
                    }

                    context.Subjects.AddRange(subjectList);
                    context.SaveChanges();
                }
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
                using (var context = new ElpCapstoneContext())
                {
                    var school = context.Schools.SingleOrDefault(x => x.Id == schoolId);
                    if (school == null)
                    {
                        throw new Exception("Not Found");
                    }

                    if (subjectNames == null || !subjectNames.Any())
                    {
                        throw new ArgumentException("Empty subject names list provided");
                    }

                    var grades = GetGradesForSchoolLevel(school.SchoolLevel);
                    var subjectList = new List<Subject>();
                    foreach (var subjectName in subjectNames)
                    {
                        var existingSubject = context.Subjects
                        .Where(s => s.SubjectName == subjectName && s.SchoolId == schoolId).ToList();

                        if (existingSubject.Any())
                        {
                            // Set IsDisabled to false for all existing subjects
                            foreach (var subject in existingSubject)
                            {
                                subject.IsDisabled = false;
                            }
                        }
                        else
                        {
                            foreach (var grade in grades)
                            {
                                try
                                {
                                    var subject = new Subject();
                                    subject.SubjectName = subjectName;
                                    subject.IsDisabled = false;
                                    subject.SchoolId = schoolId;
                                    subject.Grade = grade;
                                    subject.TotalNumberOfSession = context
                                        .SubjectInOverallPrograms
                                        .FirstOrDefault(o => o.SubjectName.Equals(subjectName) && o.Grade == grade)
                                        .TotalNumberSession;
                                    subjectList.Add(subject);
                                }
                                catch (Exception ex)
                                {
                                    throw new Exception(ex.Message);
                                }
                            }
                        }
                    }
                    context.Subjects.AddRange(subjectList);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        private List<int> GetGradesForSchoolLevel(int schoolLevel)
        {
            switch (schoolLevel)
            {
                case 2:
                    return new List<int>() { 6, 7, 8, 9 };

                case 3:
                    return new List<int>() { 10, 11, 12 };

                default:
                    throw new Exception($"Unsupported school level '{schoolLevel}'.");
            }
        }

        public void UpdateSubject(Subject subject)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(subject).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DeleteSubject(Subject subject)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.Subjects.SingleOrDefault(x => x.Id == subject.Id);
                    if (p1 == null)
                    {
                        throw new Exception("Not Found");
                    }
                    p1.IsDisabled = true;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DeleteSubjectByName(int schoolId, string subjectName)
        {
            if (string.IsNullOrEmpty(subjectName))
            {
                throw new ArgumentException("subjectName cannot be null or empty.");
            }

            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var subjectsToDelete = context.Subjects
                        .Where(subject => subject.SchoolId == schoolId && subject.SubjectName.ToLower().Equals(subjectName.ToLower()))
                        .ToList();

                    if (!subjectsToDelete.Any())
                    {
                        throw new Exception($"Subject with name '{subjectName}' not found.");
                    }

                    foreach (var subject in subjectsToDelete)
                    {
                        subject.IsDisabled = true;
                    }
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public int TotalSubject(int schoolId)
        {
            int quantity = 0;
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    quantity = context.Subjects.Where(x => x.SchoolId == schoolId).Count();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return quantity;
        }

        public List<Subject> GetSubjectOfSchoolGroupByName(int schoolId)
        {
            var listSubject = new List<Subject>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    listSubject = context.Subjects
                        .Where(d => d.SchoolId == schoolId && d.IsDisabled == false)
                        .GroupBy(s => s.SubjectName.ToLower())
                        .Select(g => g.First())
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return listSubject;
        }

        public List<Subject> GetSubjectOfSchoolToSelect(int schoolId)
        {
            var listSubject = new List<Subject>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    listSubject = context.Subjects
                        .Where(d => d.SchoolId == schoolId && d.IsDisabled == false)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return listSubject;
        }

        public List<Subject> GetGradeOfSchool(int schoolId)
        {
            var listGrade = new List<Subject>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    listGrade = context.Departments
                       .Where(d => d.SchoolId == schoolId && d.IsDisabled == false)
                       .SelectMany(d => d.Subjects.Where(s => s.IsDisabled == false))
                       .GroupBy(s => s.Grade)
                       .Select(g => g.First())
                       .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return listGrade;
        }

        public int GetSubjectByNameAndGrade(string subjectName, int grade, int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var s = context.Subjects
                        .Include(x => x.Department)
                        .FirstOrDefault(a => a.SchoolId == schoolId &&
                        a.SubjectName.Equals(subjectName) && a.Grade == grade);
                    return s?.Id ?? -1;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Subject> TeacherGetSubject(int userId)
        {
            var listSubject = new List<Subject>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var subjectsToGet = context.SubjectTeacherDetails
                        .Include(x => x.Subject)
                        .Where(x => x.TeacherId == userId)
                        .GroupBy(s => s.Subject.SubjectName.ToLower())
                        .Select(g => g.First())
                        .ToList();
                    foreach (var subjectToAdd in subjectsToGet)
                    {
                        listSubject.Add(subjectToAdd.Subject);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return listSubject;
        }

        public List<Subject> SubjectOfTeacher(int teacherId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var listSubject = new List<Subject>();
                    var list = context.SubjectTeacherDetails.Include(x => x.Subject)
                        .Where(x => x.TeacherId == teacherId)
                        .ToList();

                    foreach (var item in list)
                    {
                        listSubject.Add(item.Subject);
                    }
                    return listSubject;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<SubjectTeacherDetail> TeacherGetListGradeOfSubject(int schoolId, int userId, string subjectName)
        {
            var list = new List<SubjectTeacherDetail>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    list = context.SubjectTeacherDetails
                         .Include(x => x.Subject)
                         .Where(x => x.TeacherId == userId && x.Subject.SubjectName.ToLower().Equals(subjectName.ToLower())
                         && x.Subject.SchoolId == schoolId)
                         .OrderBy(x => x.Subject.Grade)
                         .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }

        public void AddSubjectToDepartment(int subjectId, int departmentId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    Subject subject = context.Subjects.FirstOrDefault(o => o.Id == subjectId);
                    if (subject != null)
                    {
                        subject.DepartmentId = departmentId;
                    }
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Subject> GetListSubjectOfSchoolByName(string subjectName, int schoolId)
        {
            try
            {
                List<Subject> list = new List<Subject>();
                using (var context = new ElpCapstoneContext())
                {
                    list = context.Subjects
                        .Where(o => o.SchoolId == schoolId && o.SubjectName.Contains(subjectName))
                        .ToList();
                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Subject> GetListSubjectByGrade(int grade, int schoolId)
        {
            try
            {
                List<Subject> list = new List<Subject>();
                using (var context = new ElpCapstoneContext())
                {
                    list = context.Subjects
                        .Where(o => o.SchoolId == schoolId && o.Grade == grade)
                        .ToList();
                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SaveSubjectOfTeacher(List<SubjectTeacherDetail> subjectTeacherDetails)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.SubjectTeacherDetails.AddRange(subjectTeacherDetails);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteSubjectOfTeacher(int teacherId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var tmp = context.SubjectTeacherDetails.Where(o => o.TeacherId == teacherId).ToList();
                    if (tmp.Count != 0)
                    {
                        context.RemoveRange(tmp);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void RemoveAllSubjectFromDepartment(int departmentId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Subject> listSubjectOfDepartment = context.Subjects.Where(o => o.DepartmentId == departmentId).ToList();
                    foreach (Subject subject in listSubjectOfDepartment)
                    {
                        subject.DepartmentId = null;
                    }
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool IsSujectExistInSchool(string subjectName, int grade, int schoolId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var subjectInSchool = GetSubjectOfSchoolToSelect(schoolId);
                    return subjectInSchool.Any(x => x.Grade == grade && x.SubjectName.ToLower().Equals(subjectName));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}