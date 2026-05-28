using Home_Sumilation_2.Models.Base;
using Microsoft.AspNetCore.Identity;

namespace Home_Sumilation_2.Models
{
    public class AppUser:IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    } 
}
