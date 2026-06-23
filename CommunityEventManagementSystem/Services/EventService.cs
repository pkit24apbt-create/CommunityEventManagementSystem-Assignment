using CommunityEventManagementSystem.Data;
using CommunityEventManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagementSystem.Services
{
    public class EventService
    {
        IDbContextFactory<ApplicationDbContext> contextFactory;



        public EventService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            this.contextFactory = contextFactory;
        }




        public void Add(Event record)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                context.Events.Add(record);

                context.SaveChanges();

            }

        }





        public Event? GetByID(int id)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Events

                .Include(x => x.Venue)

                .Include(x => x.Activities)

                .SingleOrDefault(x => x.EventId == id);

            }

        }





        public List<Event> GetList()
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Events

                .Include(x => x.Venue)

                .ToList();

            }

        }





        public List<Event> GetFilteredList(string searchText)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Events

                .Where(x =>
                x.EventName.ToLower()
                .Contains(searchText.ToLower()))

                .ToList();

            }

        }





        public void Update(
            int id,
            string name,
            DateTime date,
            TimeSpan time,
            string description)
        {


            var record = GetByID(id);


            if (record == null)
            {
                throw new Exception(
                "Event does not exist. Nothing to update");
            }



            record.EventName = name;

            record.EventDate = date;

            record.EventTime = time;

            record.Description = description;



            using (var context = contextFactory.CreateDbContext())
            {

                context.Events.Update(record);

                context.SaveChanges();

            }


        }





        public void Delete(int id)
        {


            var record = GetByID(id);



            if (record == null)
            {
                throw new Exception(
                "Event does not exist. Nothing to delete");
            }



            using (var context = contextFactory.CreateDbContext())
            {

                context.Events.Remove(record);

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

