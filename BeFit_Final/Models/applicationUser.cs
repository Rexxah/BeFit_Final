using Microsoft.AspNetCore.Identity;

namespace BeFit_Final.Models
{
    public class applicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
