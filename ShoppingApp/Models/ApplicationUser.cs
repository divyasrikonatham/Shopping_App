using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
namespace ShoppingApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual Cart Cart { get; set; }
    }
}