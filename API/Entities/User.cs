using System.ComponentModel.DataAnnotations;

namespace api.Entities
{
    public class User
    {   
        public int Id { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Name { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
    }
}
