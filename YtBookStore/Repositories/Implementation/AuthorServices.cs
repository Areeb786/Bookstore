using YtBookStore.Models.Domain;
using YtBookStore.Repositories.Abstract;

namespace YtBookStore.Repositories.Implementation
{
    public class AuthorServices : IAuthorService
    {
        private readonly DatabaseContext context;
        public AuthorServices(DatabaseContext databaseContext)
        {
            context = databaseContext;
        }

        public bool Add(Author model)
        {
            try 
            { 
             context.Authors.Add(model);
                context.SaveChanges();
                return true;
            }
            catch(Exception ex) 
            {
                return false;
            }
        }
        public bool Delete(int id)
        {
            try
            {
                var data = this.FindById(id);
                if (data == null)
                    return false;
                context.Remove(data);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public Author FindById(int id) 
        {
            return context.Authors.Find(id);
        }
        public IEnumerable<Author> GetAll() 
        {
            return context.Authors.ToList();
        }
        public bool Update(Author model)
        {
            try
            {
                context.Authors.Update(model);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex) 
            {
                return false;
            }
        }       

    }
}
