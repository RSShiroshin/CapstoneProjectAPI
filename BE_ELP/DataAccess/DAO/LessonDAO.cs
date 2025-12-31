using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class LessonDAO
    {
        public List<Lesson> GetListLessonOfSubject(int subjectId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Lessons
                        .Where(x => x.SubjectId == subjectId)
                        .Include(x => x.LessonPlans)
                        .ThenInclude(x => x.User)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Lesson? GetLessonById(int LessonId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Lessons
                        .FirstOrDefault(x => x.Id == LessonId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void AddLesson(Lesson lesson)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Lessons.Add(lesson);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateLesson(Lesson lesson)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(lesson).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteLesson(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var lesson = context.Lessons.FirstOrDefault(x => x.Id == id);
                    if (lesson != null)
                    {
                        context.Lessons.Remove(lesson);
                    }
                    else
                    {
                        throw new Exception("Can't found Lesson");
                    }
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}