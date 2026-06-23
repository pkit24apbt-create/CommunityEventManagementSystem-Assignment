using CommunityEventManagementSystem.Data;
using CommunityEventManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagementSystem.Services
{
    public class ParticipantService
    {
        IDbContextFactory<ApplicationDbContext> contextFactory;



        public ParticipantService(
        IDbContextFactory<ApplicationDbContext> contextFactory)
        {

            this.contextFactory = contextFactory;

        }





        public void Add(Participant record)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                context.Participants.Add(record);

                context.SaveChanges();

            }

        }





        public Participant? GetByID(int id)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Participants
                .SingleOrDefault(x => x.ParticipantId == id);

            }

        }





        public List<Participant> GetList()
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Participants.ToList();

            }

        }





        public List<Participant> GetFilteredList(string searchText)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                return context.Participants

                .Where(x =>
                x.Name.ToLower()
                .Contains(searchText.ToLower()))

                .ToList();

            }

        }





        public void Delete(int id)
        {


            var record = GetByID(id);


            if (record == null)
            {

                throw new Exception(
                "Participant not found");

            }



            using (var context = contextFactory.CreateDbContext())
            {

                context.Participants.Remove(record);

                context.SaveChanges();

            }


        }
        public void Update(Participant record)
        {

            using (var context = contextFactory.CreateDbContext())
            {

                context.Participants.Update(record);

                context.SaveChanges();

            }

        }


    }
}
