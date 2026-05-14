using Microsoft.EntityFrameworkCore;
using UserServices.Data.Entities;

namespace UserServices.Data
{
    public class DataContext :DbContext
    {
        public DataContext(DbContextOptions<DataContext> options):base(options)
        {
            
        }

        public DbSet<Users> users => Set<Users>(); 
   
    }
}
