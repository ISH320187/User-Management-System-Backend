using WebAPI.Models;

namespace WebAPI.Data
{
   

 public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            // --- ROLES ---
            var rolesToAdd = new List<Role>
            {
                new Role { Code = "admin", Name = "Admin", Id = "0001" },
                new Role { Code = "Teacher", Name = "Teacher", Id = "2097" },
                new Role { Code = "staff", Name = "Staff", Id = "0493" },
                new Role { Code = "Principal", Name = "Principal", Id = "70ae" },
                new Role { Code = "security", Name = "security", Id = "835e" },
                new Role { Code = "Director", Name = "Director", Id = "156a" },
                new Role { Code = "HOD", Name = "HOD", Id = "b7f1" }
            };

            foreach (var role in rolesToAdd)
            {
                if (!context.Roles.Any(r => r.Code == role.Code))
                {
                    context.Roles.Add(role);
                }
            }

            // --- USERS ---
            var usersToAdd = new List<User>

            {
                new User { Id = "admin01", Name = "Admin User", Password = "123456", Email = "admin1@gmail.com", Gender = "female", Role = "admin", IsActive = true },
                new User { Id = "teacher01", Name = "Sashi Singh", Password = "123336", Email = "sashi@gmail.com", Gender = "female", Role = "Teacher", IsActive = true },
                new User { Id = "staff01", Name = "Priya Kashyap", Password = "987654", Email = "priya@gmail.com", Gender = "female", Role = "staff", IsActive = true },
                new User { Id = "user02", Name = "Naina Sharma", Password = "123456", Email = "naina@gmail.com", Gender = "female", Role = "staff", IsActive = true },
                new User { Id = "user03", Name = "Rohit Verma", Password = "123456", Email = "rohit@gmail.com", Gender = "male", Role = "Teacher", IsActive = true },
                new User { Id = "user04", Name = "Priyanshi Gupta", Password = "123456", Email = "priyanshi@gmail.com", Gender = "female", Role = "staff", IsActive = true },
                new User { Id = "user05", Name = "Amit Kumar", Password = "123456", Email = "amit@gmail.com", Gender = "male", Role = "Teacher", IsActive = true },
                new User { Id = "user06", Name = "Simran Kaur", Password = "123456", Email = "simran@gmail.com", Gender = "female", Role = "staff", IsActive = true },
                new User { Id = "user07", Name = "Vikram Singh", Password = "123456", Email = "vikram@gmail.com", Gender = "male", Role = "Teacher", IsActive = true },
                new User { Id = "user08", Name = "Neha Sharma", Password = "123456", Email = "neha@gmail.com", Gender = "female", Role = "staff", IsActive = true },
                new User { Id = "user09", Name = "Rajesh Kumar", Password = "123456", Email = "rajesh@gmail.com", Gender = "male", Role = "Teacher", IsActive = true }
            };

            foreach (var user in usersToAdd)
            {
                if (!context.Users.Any(u => u.Id == user.Id))
                {
                    context.Users.Add(user);
                }
            }

            context.SaveChanges();
        }
    }
}