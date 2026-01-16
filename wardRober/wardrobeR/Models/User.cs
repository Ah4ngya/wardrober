using Microsoft.AspNetCore.Identity;

namespace wardrobeR.Models
{
    public class User : IdentityUser
    {
        public List<Item> Items { get; set; }
    }
}
