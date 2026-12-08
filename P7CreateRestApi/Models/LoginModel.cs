using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage ="L'utilisateur est obligatoire.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage ="Le mot de passe est obligatoire.")]
        public string Password { get; set; } = string.Empty;
    }
}
