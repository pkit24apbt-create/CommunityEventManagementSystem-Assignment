using CommunityEventManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using CommunityEventManagementSystem.Data.Models;

namespace CommunityEventManagementSystem.Services
{
    public class ActivityService
    {
        IDbContextFactory<ApplicationDbContext> contextFactory;



        public ActivityService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
        {

            this.contextFactory = contextFactory;

        }




        public void Add(Activity record)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                context.Activities.Add(record);

                context.SaveChanges();

            }

        }




        public List<Activity> GetList()
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Activities.ToList();

            }

        }




        public Activity? GetByID(int id)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Activities

                .SingleOrDefault(x => x.ActivityId == id);

            }

        }




        public void Delete(int id)
        {

            var record = GetByID(id);


            if (record == null)
            {

                throw new Exception(
                "Activity not found");

            }


            using (var context = contextFactory.CreateDbContext())
            {

                context.Activities.Remove(record);

                context.SaveChanges();

            }


        }
        public void Update(Activity record)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                context.Activities.Update(record);

                context.SaveChanges();

            }

        }


    }
}
