using UserServices.Data.Entities;
using UserServices.Model;

namespace UserServices.Service
{
    public interface IUserService
    {
        Task<List<Users>> GetAllUser();
        Task<Users> GetUserById(int id);
        Task<bool> AddUserAsync(UserModal user);    
        Task<bool> UpdateUser(int id,UserModal usermodal);
        Task<bool> DeleteUser(int id);

    }
}
