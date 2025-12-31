using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class SubjectPlanDAO
    {
        public SubjectPlan? GetSubjectPlanByPlanId(int PlanId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.SubjectPlans.FirstOrDefault(x => x.Id == PlanId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public SubjectPlan? GetSubjectPlanByUserIdAndSubjectId(int UserId, int SubjectId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.SubjectPlans.FirstOrDefault(x => x.UserId == UserId
                                       && x.SubjectId == SubjectId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public SubjectPlan? GetSubjectPlanByUserIdAndSubjectId(int UserId, int SubjectId, int Status)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.SubjectPlans.FirstOrDefault(x => x.UserId == UserId
                                       && x.SubjectId == SubjectId && x.Status == Status);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void SaveSubjectPlan(SubjectPlan newSubjectPlan)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.SubjectPlans.Add(newSubjectPlan);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateSubjectPlan(SubjectPlan subjectPlan)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(subjectPlan).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DeleteSubjectPlan(int subjectPlanId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.SubjectPlans.SingleOrDefault(x => x.Id == subjectPlanId);
                    if (p1 == null)
                    {
                        throw new Exception("Subject Plan Not Found!");
                    }
                    context.SubjectPlans.Remove(p1);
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