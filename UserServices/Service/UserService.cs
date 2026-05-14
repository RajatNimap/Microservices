using Microsoft.EntityFrameworkCore;
using UserServices.Data;
using UserServices.Data.Entities;
using UserServices.Model;

namespace UserServices.Service
{
    public class UserService : IUserService
    {       
        private readonly DataContext _db; 
        public UserService(DataContext db){ 
            _db=db;
        }
        public async Task<bool> AddUserAsync(UserModal user)
        {
            var data = new Users
            {
                Name = user.Name,
                Age = user.Age,
                Email = user.Email,
                Password = user.Password,
                Role = user.Role,   

            };
            await _db.users.AddAsync(data);
            int result =await _db.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var users = await _db.users.FindAsync(id);
            if (users == null)
            {
                return false;
            }

            _db.users.Remove(users);

            int result = await _db.SaveChangesAsync();

            return result > 0;
        }

        public async Task<List<Users>> GetAllUser()
        {
            return await _db.users.ToListAsync();
        }

        public async Task<Users?> GetUserById(int id)
        {
           return  await _db.users.FirstOrDefaultAsync(x=>x.Id== id);
          
           
        }

        public async Task<bool> UpdateUser(int id, UserModal usermodal)
        {
            var data = await _db.users.FirstOrDefaultAsync(x => x.Id == id);
            if(data == null)
            {
                return false;
            }

            data.Name = usermodal.Name;
            data.Age = usermodal.Age;
            data.Email = usermodal.Email;
            data.Password = usermodal.Password;
            data.Role = usermodal.Role;

            int result = await _db.SaveChangesAsync();

            return result > 0;

        }
    }
}
