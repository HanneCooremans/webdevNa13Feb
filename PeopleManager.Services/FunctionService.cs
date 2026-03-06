using PeopleManager.Model;
using PeopleManager.Repository;

namespace PeopleManager.Services
{
    public class FunctionService(PeopleManagerDbContext dbContext)
    {
        //Find (lijst)
        public IList<Function> Find()
        {
            var functions = dbContext.Functions
                .ToList();

            return functions;
        }

        //Get (één)
        public Function? Get(int id)
        {
            var function = dbContext.Functions
                .FirstOrDefault(f => f.Id == id);

            return function;
        }


        //Create
        public Function? Create(Function function)
        {
            dbContext.Functions.Add(function);
            dbContext.SaveChanges();
            return Get(function.Id);
        }

        //Update
        public Function? Update(int id, Function updatedFunction)
        {
            var existingFunction = dbContext.Functions.FirstOrDefault(f => f.Id == id);
            if (existingFunction == null)
            {
                return null;
            }

            existingFunction.Name = updatedFunction.Name;

            dbContext.SaveChanges();

            return Get(existingFunction.Id);
        }

        //Delete
        public void Delete(int id)
        {
            var functions = dbContext.Functions.FirstOrDefault(f => f.Id == id);

            if (functions == null)
            {
                return;
            }

            dbContext.Functions.Remove(functions);
            dbContext.SaveChanges();
        }
    }
}
