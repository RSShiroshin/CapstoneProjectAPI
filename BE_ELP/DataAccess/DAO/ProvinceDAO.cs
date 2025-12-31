using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class ProvinceDAO
    {
        public List<Province> GetProvinces()
        {
            var list = new List<Province>();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    list = context.Provinces.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }

        public static Province? GetProvince(string ProvinceCode)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Provinces.FirstOrDefault(a => a.ProvinceCode.Equals(ProvinceCode));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static void SaveProvince(Province province)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Provinces.Add(province);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString());
            }
        }

        public static void UpdateProvince(Province province)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(province).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteProvince(Province province)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.Provinces.SingleOrDefault(a => a.ProvinceCode.Equals(province.ProvinceCode));
                    if (p1 == null)
                    {
                        throw new Exception("Not Found");
                    }
                    context.Provinces.Remove(p1);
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