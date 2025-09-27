using Microsoft.AspNetCore.Identity;

namespace CairoSteps_Api.Model.Domain
{
    public class ApplicationUser:IdentityUser
    {
        public string Name { get; set; }
    }
}
