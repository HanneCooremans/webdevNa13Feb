using Microsoft.EntityFrameworkCore;
using PeopleManager.Model;
using PeopleManager.Repository;

namespace PeopleManager.Services
{
    public class PersonService(PeopleManagerDbContext dbContext)
    {
        //Find (lijst)
        public IList<Person> Find()
        {
            var people = dbContext.People
                .Include(p => p.Function)
                .ToList();

            return people;
        }

        //Get (één)
        public Person? Get(int id)
        {
            var person = dbContext.People
                .Include(p => p.Function)
                .FirstOrDefault(p => p.Id == id);

            return person;
        }


        //Create
        public Person? Create(Person person)
        {
            dbContext.People.Add(person);
            dbContext.SaveChanges();
            return Get(person.Id);
        }

        //Update
        public Person? Update(int id, Person updatedPerson)
        {
            var existingPerson = dbContext.People.FirstOrDefault(p => p.Id == id);
            if (existingPerson == null)
            {
                return null;
            }

            existingPerson.FirstName = updatedPerson.FirstName;
            existingPerson.LastName = updatedPerson.LastName;
            existingPerson.Email = updatedPerson.Email;
            existingPerson.FunctionId = updatedPerson.FunctionId;

            dbContext.SaveChanges();

            return Get(existingPerson.Id);
        }

        //Delete
        public void Delete(int id)
        {
            var person = dbContext.People.FirstOrDefault(p => p.Id == id);

            if (person == null)
            {
                return;
            }

            dbContext.People.Remove(person);
            dbContext.SaveChanges();
        }
    }
}
