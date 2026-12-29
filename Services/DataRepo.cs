using Mika2027.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mika2027.Services
{
    public class DataRepo
    {
        private static DataRepo instance;
        public static DataRepo Instance {
            set{if (instance == null) instance = new DataRepo();}
                get { return instance; }
            }
        

        public List<User> users = new List<User>();
        public List<Yarn> yarns = new List<Yarn>();

        //public void LoadUserFakeData()
        //{
        //    users.Add(new User { Email = "rom@example.com", Password = "ron12345", FullName = "Ron Cohen" });
        //    users.Add(new User { Email = "daniel@example.com", Password = "Daniel456", FullName = "Daniel Levi" });
        //    users.Add(new User { Email = "noa@example.com", Password = "Noa12345", FullName = "Noa Israel" });
        //    users.Add(new User { Email = "test@example.com", Password = "Test12345", FullName = "Test User" });
        //    users.Add(new User { Email = "yarnlover@example.com", Password = "Yarn12345", FullName = "Emily Brown" });
        //}

        //public void LoadYarnFakeData()
        //{
        //    yarns.Add(new Yarn
        //    {
        //        Name = "Beach Ball",
        //        Brand = "Lily Sugar N'cream",
        //        Weight = 4,
        //        Grams = 57.0,
        //        Meters = 95,
        //        Materials = new List<Material> { new Material { FiberName = "Cotton", Percent = 100 } },
        //        Colors = new List<string> { "Blue", "White", "Purple", "Green" },
        //        Skeins = 3,
        //        ColorLot = null,
        //        IsNaturalFibers = true,
        //        IsMachineWashable = true,
        //        IsVarigated = true,
        //        Image = "beach_ball.png"
        //    });

        //    yarns.Add(new Yarn
        //    {
        //        Name = "Sugar Jewels",
        //        Brand = "Lily Sugar N'cream",
        //        Weight = 4,
        //        Grams = 57.0,
        //        Meters = 95,
        //        Materials = new List<Material> { new Material { FiberName = "Cotton", Percent = 100 } },
        //        Colors = new List<string> { "Blue", "Purple", "Pink" },
        //        Skeins = 3,
        //        ColorLot = null,
        //        IsNaturalFibers = true,
        //        IsMachineWashable = true,
        //        IsVarigated = true,
        //        Image = "sugar_jewels.png"
        //    });

        //    yarns.Add(new Yarn
        //    {
        //        Name = "Plush",
        //        Brand = "BIG TWIST",
        //        Weight = 6,
        //        Grams = 300,
        //        Meters = 153,
        //        Materials = new List<Material> { new Material { FiberName = "Polyester", Percent = 100 } },
        //        Colors = new List<string> { "Pink" },
        //        Skeins = 1,
        //        ColorLot = null,
        //        IsNaturalFibers = false,
        //        IsMachineWashable = true,
        //        IsVarigated = false,
        //        Image = "plush_pink.png"
        //    });

        //    yarns.Add(new Yarn
        //    {
        //        Name = "Heartland-Frosted Ember",
        //        Brand = "Lion Brand",
        //        Weight = 4,
        //        Grams = 142,
        //        Meters = 251,
        //        Materials = new List<Material> { new Material { FiberName = "Acrylic", Percent = 80 }, new Material { FiberName = "Wool", Percent = 20 } },
        //        Colors = new List<string> { "Orange" },
        //        Skeins = 2,
        //        ColorLot = null,
        //        IsNaturalFibers = false,
        //        IsMachineWashable = true,
        //        IsVarigated = false,
        //        Image = "heartland_frosted_amber.png"
        //    });

        //    yarns.Add(new Yarn
        //    {
        //        Name = "Wool-Ease Thick & Quick",
        //        Brand = "Lion Brand",
        //        Weight = 6,
        //        Grams = 170,
        //        Meters = 106,
        //        Materials = new List<Material> { new Material { FiberName = "Acrylic", Percent = 80 }, new Material { FiberName = "Wool", Percent = 20 } },
        //        Colors = new List<string> { "Blue" },
        //        Skeins = 4,
        //        ColorLot = null,
        //        IsNaturalFibers = false,
        //        IsMachineWashable = true,
        //        IsVarigated = false,
        //        Image = "thick_and_quick_blue.png"
        //    });

        //    yarns.Add(new Yarn
        //    {
        //        Name = "Cotton Fair Multi",
        //        Brand = "Premier Yarns",
        //        Weight = 4,
        //        Grams = 100,
        //        Meters = 317,
        //        Materials = new List<Material> { new Material { FiberName = "Cotton", Percent = 50 }, new Material { FiberName = "Acrylic", Percent = 50 } },
        //        Colors = new List<string> { "Turquoise", "Coral", "Lime", "Grey" },
        //        Skeins = 3,
        //        ColorLot = null,
        //        IsNaturalFibers = false,
        //        IsMachineWashable = true,
        //        IsVarigated = true,
        //        Image = "cotton_fair_turquoise.png"
        //    });
        //}

        public Task<bool> CheckUserAuth(string email, string password)
        {
            var user = users.Find(u => u.Email.ToLower() == email.ToLower() && u.Password == password);
            return Task.FromResult(user != null);
        }

        public Task<bool> CheckEmailExists(string email)
        {
            var user = users.Find(u => u.Email.ToLower() == email.ToLower());
            return Task.FromResult(user != null);
        }

        public Task AddUser(string email, string password, string fullName)
        {
            users.Add(new User { FullName = fullName, Email = email, Password = password });
            return Task.CompletedTask;
        }

        public Task<bool> AddYarn(Yarn yarn)
        {
            if (yarn is null || string.IsNullOrWhiteSpace(yarn.Name)) return Task.FromResult(false);
            if (yarns.Any(y => y.Name.Equals(yarn.Name, StringComparison.OrdinalIgnoreCase))) return Task.FromResult(false);

            if (string.IsNullOrWhiteSpace(yarn.Id)) yarn.Id = Guid.NewGuid().ToString();
            yarns.Add(yarn);
            return Task.FromResult(true);
        }

        public Task<bool> UpdateYarn(Yarn yarn)
        {
            if (yarn is null || string.IsNullOrWhiteSpace(yarn.Id) || string.IsNullOrWhiteSpace(yarn.Name))
                return Task.FromResult(false);

            var existing = yarns.FirstOrDefault(y => y.Id == yarn.Id);
            if (existing is null) return Task.FromResult(false);

            if (yarns.Any(y => y.Id != yarn.Id && y.Name.Equals(yarn.Name, StringComparison.OrdinalIgnoreCase)))
                return Task.FromResult(false);

            existing.Name = yarn.Name;
            existing.Brand = yarn.Brand;
            existing.Weight = yarn.Weight;
            existing.Grams = yarn.Grams;
            existing.Meters = yarn.Meters;
            existing.Materials = yarn.Materials;
            existing.Colors = yarn.Colors;
            existing.Skeins = yarn.Skeins;
            existing.ColorLot = yarn.ColorLot;
            existing.IsNaturalFibers = yarn.IsNaturalFibers;
            existing.IsMachineWashable = yarn.IsMachineWashable;
            existing.IsVarigated = yarn.IsVarigated;
            existing.Image = yarn.Image;

            return Task.FromResult(true);
        }

        public Task<bool> DeleteYarn(Yarn yarn)
        {
            if (yarn is null) return Task.FromResult(false);
            return Task.FromResult(yarns.Remove(yarn));
        }

        public Task<Yarn?> GetYarn(string name)
        {
            return Task.FromResult(yarns.FirstOrDefault(y => y.Name == name));
        }

        public Task<Yarn?> GetYarnById(string id)
        {
            return Task.FromResult(yarns.FirstOrDefault(y => y.Id == id));
        }
    }
}