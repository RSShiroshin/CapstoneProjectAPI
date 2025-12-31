using ELP_DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace ELP_DataAccess.DAO
{
    public class NotificationDAO
    {
        public async Task<List<Notification>> GetNotificationByUser(int userId)
        {
            var list = new List<Notification>();
            DateTime now = DateTime.Now.ToLocalTime();
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    list = await context.Notifications.Where(x => x.UserId == userId
                    && x.Time.Date >= now.AddDays(-6).Date
                    && x.Time.Date <= now).ToListAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return list;
        }
        public Notification? GetNotification(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    return context.Notifications.FirstOrDefault(a => a.Id == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void SaveNotification(Notification noti)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Notifications.Add(noti);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString());
            }
        }

        public void SaveListNotification(List<Notification> noti)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Notifications.AddRange(noti);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.ToString());
            }
        }

        public void UpdateNotification(Notification subject)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    context.Entry(subject).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
        public void DeleteNotification(Notification subject)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    var p1 = context.Notifications.SingleOrDefault(x => x.Id == subject.Id);
                    if (p1 == null)
                    {
                        throw new Exception("Not Found");
                    }
                    context.Notifications.Remove(p1);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public void ChangeNotifyStatus(int id)
        {
            try
            {
                using (var context = new ElpCapstoneContext())
                {
                    Notification noti = context.Notifications.FirstOrDefault(o => o.Id == id);
                    noti.IsReaded = true;
                    context.Entry(noti).State = EntityState.Modified;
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