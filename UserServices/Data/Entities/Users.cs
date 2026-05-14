using System.ComponentModel.DataAnnotations;

namespace UserServices.Data.Entities
{
    public class Users
    {

        public int Id { get; set; }     
        public string? Name { get; set; }
        public int Age { get; set; }    
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }    

    }
}
