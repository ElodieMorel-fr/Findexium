using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.Models
{
    public class UserRequest
    {
        [Required(ErrorMessage = "Le login de l'utilisateur est obligatoire.")]
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le rôle de l'utilisateur est obligatoire.")]
        public string Role { get; set; } = string.Empty;
    }
}
