using ELP_DataAccess.Models;

namespace ELP_DataAccess.DAO
{
    public class UserRoleDAO
    {
        public int AddRoleForPrincipal(UserRole u)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    bool isDuplicate = context.UserRoles.Any(x => x.UserId == u.UserId && x.RoleId == u.RoleId);
                    if (isDuplicate)
                    {
                        return -1;
                    }
                    context.UserRoles.Add(u);
                    context.SaveChanges();
                    int newUserRoleId = u.Id;
                    return newUserRoleId;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString());
            }
        }
    }
}