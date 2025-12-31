using ELP_DataAccess.Models;

namespace ELP_DataAccess.DAO
{
    public class RoleDAO
    {
        public List<Role> GetRoleByUserId(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<Role> roles = context.UserRoles.Where(o => o.UserId == id).Select(o => o.Role).ToList();
                    return roles;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<UserRole> GetUserRoleByUserId(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    List<UserRole> roles = context.UserRoles.Where(o => o.UserId == id).ToList();
                    return roles;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void AddRoleOfUser(int UserId, int RoleId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var userRole = new UserRole { UserId = UserId, RoleId = RoleId };
                    context.UserRoles.Add(userRole);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void RemoveRoleOfUser(int userId, int roleId)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var userRole = context.UserRoles.FirstOrDefault(o => o.UserId == userId && o.RoleId == roleId);
                    if (userRole != null)
                    {
                        context.UserRoles.Remove(userRole);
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