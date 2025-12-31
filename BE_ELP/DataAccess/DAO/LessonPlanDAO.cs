using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class LessonPlanDAO
    {
        public LessonPlan? GetLessonPlanByPlanId(int PlanId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.LessonPlans.FirstOrDefault(x => x.Id == PlanId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<LessonPlan> GetLessonPlanByUserIdAndLessonId(int UserId, int LessonId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.LessonPlans.Where(x => x.LessonId == LessonId && x.UserId == UserId).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<LessonPlan> GetLessonPlanByUserIdAndLessonId(int UserId, int LessonId, int Status)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.LessonPlans.Where(x => x.LessonId == LessonId && x.UserId == UserId && x.Status == Status).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<LessonPlan> GetLessonPlanByLessonId(int LessonId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.LessonPlans.Where(x => x.LessonId == LessonId).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SaveLessonPlan(LessonPlan newLessonPlan)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.LessonPlans.Add(newLessonPlan);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateLessonPlan(LessonPlan lessonPlan)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(lessonPlan).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DeleteLessonPlan(int lessonPlanId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.LessonPlans.SingleOrDefault(x => x.Id == lessonPlanId);
                    if (p1 == null)
                    {
                        throw new Exception("Lesson Plan Not Found!");
                    }
                    context.LessonPlans.Remove(p1);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}