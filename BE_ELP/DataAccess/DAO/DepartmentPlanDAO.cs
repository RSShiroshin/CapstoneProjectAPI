using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class DepartmentPlanDAO
    {
        public DepartmentPlan? GetDepartmentPlanByPlanId(int PlanId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.DepartmentPlans.FirstOrDefault(x => x.Id == PlanId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DepartmentPlan? GetDepartmentPlanByDepartmentId(int DepartmentId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.DepartmentPlans.FirstOrDefault(x => x.DepartmentId == DepartmentId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DepartmentPlan? GetDepartmentPlanByDepartmentId(int DepartmentId, int Status)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.DepartmentPlans.FirstOrDefault(x => x.DepartmentId == DepartmentId && x.Status == Status);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SaveDepartmentPlan(DepartmentPlan newDepartmentPlan)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.DepartmentPlans.Add(newDepartmentPlan);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateDepartmentPlan(DepartmentPlan departmentPlan)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(departmentPlan).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DeleteDepartmentPlan(int departmentPlanId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.DepartmentPlans.SingleOrDefault(x => x.Id == departmentPlanId);
                    if (p1 == null)
                    {
                        throw new Exception("Department Plan Not Found!");
                    }
                    context.DepartmentPlans.Remove(p1);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public DepartmentSubjectPlan? GetDepartmentSubjectPlanbyPlanId(int PlanId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.DepartmentSubjectPlans.FirstOrDefault(x => x.Id == PlanId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DepartmentSubjectPlan? GetDepartmentSubjectPlan(int DepartmentId, int SubjectId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.DepartmentSubjectPlans.FirstOrDefault(x => x.DepartmentId == DepartmentId && x.SubjectId == SubjectId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DepartmentSubjectPlan? GetDepartmentSubjectPlan(int DepartmentId, int SubjectId, int Status)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.DepartmentSubjectPlans.FirstOrDefault(x => x.DepartmentId == DepartmentId && x.SubjectId == SubjectId
                    && x.Status == Status);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void SaveDepartmentSubjectPlan(DepartmentSubjectPlan newDepartmentSubjectPlan)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.DepartmentSubjectPlans.Add(newDepartmentSubjectPlan);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void UpdateDepartmentSubjectPlan(DepartmentSubjectPlan DepartmentSubjectPlan)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(DepartmentSubjectPlan).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void DeleteDepartmentSubjectPlan(int DepartmentSubjectPlanId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.DepartmentSubjectPlans.SingleOrDefault(x => x.Id == DepartmentSubjectPlanId);
                    if (p1 == null)
                    {
                        throw new Exception("Not Found!");
                    }
                    context.DepartmentSubjectPlans.Remove(p1);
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