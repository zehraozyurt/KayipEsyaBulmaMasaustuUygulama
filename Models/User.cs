using System.Collections.Generic;

namespace kayipbulma.Models
{
    public class User
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public List<Item> MyListings { get; set; } = new List<Item>();
        public List<Item> DeliveredItems { get; set; } = new List<Item>();
    }
}