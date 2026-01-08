using System.ComponentModel.DataAnnotations;

namespace FastKartMPA201.ViewModels.UserViewModel
{
    public class LoginVM
    {
        [Required, EmailAddress]
        public string EmailAddress { get; set; }

        [Required, MaxLength(32), MinLength(3), DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
