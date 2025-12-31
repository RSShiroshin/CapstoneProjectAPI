using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class DistrictService : IDistrictService
    {
        public DistrictDAO districtDAO;

        public DistrictService(DistrictDAO districtDAO)
        {
            this.districtDAO = districtDAO;
        }

        public List<District> GetDistrictsByProvinceId(string provinceId)
        {
            List<District> districts = new List<District>();
            try
            {
                districts = districtDAO.GetDistrictsByProvinceId(provinceId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return districts;
        }
    }
}