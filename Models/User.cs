using System;

namespace Mika2027.Models
{
    public class User
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public List<Project> Projects { get; set; }
        public List<Yarn> YarnInventory { get; set; } = new List<Yarn>();
        






    }
}