using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.Models
{
    public class LoginModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required]
        [MinLength(8, ErrorMessage ="Le mot de passe doit contenir au minimum 8 caractères")]
        public string Password { get; set; } = string.Empty;
    }
}
