using System.ComponentModel.DataAnnotations;

namespace api.Dtos
{
    public class LoginDto
    {
        [EmailAddress]
        public string Email { get; set; }
        public bool RememberMe { get; set; }
        public string Password { get; set; }
    }
}
