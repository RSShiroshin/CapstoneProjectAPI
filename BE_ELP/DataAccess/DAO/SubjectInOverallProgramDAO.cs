using ELP_DataAccess.Models;

namespace ELP_DataAccess.DAO
{
    public class SubjectInOverallProgramDAO
    {
        public SubjectInOverallProgram? GetSubjectInOverallProgram(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.SubjectInOverallPrograms.FirstOrDefault(x => x.Id == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<SubjectInOverallProgram> GetAllSubjectGroupByName(int schoolLevel)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    switch (schoolLevel)
                    {
                        case 0: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 6 && x.Grade <= 12).GroupBy(s => s.SubjectName.ToLower()).Select(g => g.First()).ToList();
                        case 1: return context.SubjectInOverallPrograms.Where(x => x.Grade <= 5).GroupBy(s => s.SubjectName.ToLower()).Select(g => g.First()).ToList();
                        case 2: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 6 && x.Grade <= 9).GroupBy(s => s.SubjectName.ToLower()).Select(g => g.First()).ToList();
                        case 3: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 10).GroupBy(s => s.SubjectName.ToLower()).Select(g => g.First()).ToList();
                        default: return new List<SubjectInOverallProgram>();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<SubjectInOverallProgram> GetComplusorySubjectByLevel(int level)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    switch (level)
                    {
                        case 0: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 6 && x.Grade <= 12 && x.isCompulsory == true).ToList();
                        case 1: return context.SubjectInOverallPrograms.Where(x => x.Grade <= 5 && x.isCompulsory == true).ToList();
                        case 2: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 6 && x.Grade <= 9 && x.isCompulsory == true).ToList();
                        case 3: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 10 && x.isCompulsory == true).ToList();
                        default: return new List<SubjectInOverallProgram>();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<SubjectInOverallProgram> GetNonComplusorySubjectByLevel(int level)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    switch (level)
                    {
                        case 0: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 6 && x.Grade <= 12 && x.isCompulsory == false).ToList();
                        case 1: return context.SubjectInOverallPrograms.Where(x => x.Grade <= 5 && x.isCompulsory == false).ToList();
                        case 2: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 6 && x.Grade <= 9 && x.isCompulsory == false).ToList();
                        case 3: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 10 && x.isCompulsory == false).ToList();
                        default: return new List<SubjectInOverallProgram>();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<SubjectInOverallProgram> GetAllSubjectByLevel(int level)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    switch (level)
                    {
                        case 0: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 6 && x.Grade <= 12).ToList();
                        case 1: return context.SubjectInOverallPrograms.Where(x => x.Grade <= 5).ToList();
                        case 2: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 6 && x.Grade <= 9).ToList();
                        case 3: return context.SubjectInOverallPrograms.Where(x => x.Grade >= 10).ToList();
                        default: return new List<SubjectInOverallProgram>();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void AddSubjectInOverallProgram(SubjectInOverallProgram subjectInOverallProgram)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.SubjectInOverallPrograms.Add(subjectInOverallProgram);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void AddSubjectInOverallProgram(List<SubjectInOverallProgram> subjectInOverallProgram)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.SubjectInOverallPrograms.AddRange(subjectInOverallProgram);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteSubjectInOverallProgram(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var tmp = context.SubjectInOverallPrograms.FirstOrDefault(p => p.Id == id);
                    if (tmp == null)
                    {
                        throw new Exception("Not Found");
                    }
                    context.SubjectInOverallPrograms.Remove(tmp);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void DeleteAll()
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var entities = context.Set<SubjectInOverallProgram>();
                    context.SubjectInOverallPrograms.RemoveRange(entities);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}