using Microsoft.AspNetCore.Identity;

namespace FastKartMPA201.Models
{
    public class AppUser : IdentityUser
    {
        public string Fullname { get; set; }
    }
}
