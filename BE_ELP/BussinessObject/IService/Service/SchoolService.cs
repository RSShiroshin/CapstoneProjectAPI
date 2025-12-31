using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class SchoolService : ISchoolService
    {
        public SchoolDAO schoolDAO;

        public SchoolService(SchoolDAO schoolDAO)
        {
            this.schoolDAO = schoolDAO;
        }

        public void DisableSchool(School s)
        {
            try
            {
                schoolDAO.DeleteSchool(s);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public List<School> GetAllSchools()
        {
            List<School> schools = new List<School>();
            try
            {
                schools = schoolDAO.GetSchools();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return schools;
        }

        public School GetSchoolById(int schoolId)
        {
            School s = new School();
            try
            {
                s = schoolDAO.GetSchool(schoolId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return s;
        }

        public int TotalSchool()
        {
            int totalSchool = 0;
            try
            {
                totalSchool = schoolDAO.GetTotalSchool();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return totalSchool;
        }

        public int TotalSchool(string key)
        {
            int totalSchool = 0;
            try
            {
                totalSchool = schoolDAO.GetTotalSchool(key);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return totalSchool;
        }

        public List<School> GetSchoolsByPaging(int page, int pageSize)
        {
            List<School> p = new List<School>();
            try
            {
                p = schoolDAO.GetSchoolsByPaging(page, pageSize);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return p;
        }

        public List<School> GetSchoolsByPaging(int page, int pageSize, string key)
        {
            List<School> p = new List<School>();
            try
            {
                p = schoolDAO.GetSchoolsByPaging(page, pageSize, key);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return p;
        }

        public int AddSchool(School s)
        {
            try
            {
                return schoolDAO.SaveSchool(s);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public int UpdateSchool(School s)
        {
            try
            {
                return schoolDAO.UpdateSchool(s);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public List<School> GetListDeletedSchools()
        {
            List<School> schools = new List<School>();
            try
            {
                schools = schoolDAO.GetListDeletedSchool();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return schools;
        }

        public void UnlockSchool(School s)
        {
            try
            {
                schoolDAO.UnlockSchool(s);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}