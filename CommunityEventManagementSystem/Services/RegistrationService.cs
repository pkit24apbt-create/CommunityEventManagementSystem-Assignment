using CommunityEventManagementSystem.Data;
using CommunityEventManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagementSystem.Services
{
    public class RegistrationService
    {
        IDbContextFactory<ApplicationDbContext> contextFactory;



        public RegistrationService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
        {

            this.contextFactory = contextFactory;

        }





        public void Add(Registration record)
        {

            using (var context = contextFactory.CreateDbContext())
            {


                record.RegistrationDate =
                DateTime.Now;


                context.Registrations.Add(record);

                context.SaveChanges();


            }

        }





        public List<Registration> GetList()
        {

            using (var context = contextFactory.CreateDbContext())
            {


                return context.Registrations

                .Include(x => x.Event)

                .Include(x => x.Participant)

                .ToList();


            }

        }





        public void Delete(int id)
        {

            using (var context = contextFactory.CreateDbContext())
            {


                var record =
                context.Registrations
                .SingleOrDefault(x => x.RegistrationId == id);



                if (record == null)
                {

                    throw new Exception(
                    "Registration not found");

                }



                context.Registrations.Remove(record);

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

