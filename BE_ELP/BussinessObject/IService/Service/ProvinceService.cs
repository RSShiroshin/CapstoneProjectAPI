using ELP_DataAccess.DAO;
using ELP_DataAccess.Models;

namespace ELP_BussinessLogic.IService.Service
{
    public class ProvinceService : IProvinceService
    {
        public ProvinceDAO provinceDAO;

        public ProvinceService(ProvinceDAO provinceDAO)
        {
            this.provinceDAO = provinceDAO;
        }

        public List<Province> GetProvinces()
        {
            List<Province> provinces = new List<Province>();
            try
            {
                provinces = provinceDAO.GetProvinces();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return provinces;
        }
    }
}