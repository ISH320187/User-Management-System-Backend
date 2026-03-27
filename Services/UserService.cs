using WebAPI.Data;
using WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync() => await _context.Users.ToListAsync();

        public async Task<User> GetUserByIdAsync(string id) => await _context.Users.FindAsync(id);


        public async Task<User> CreateUserAsync(User user)
        {
            
            if (string.IsNullOrEmpty(user.Name) || user.Name == "string")
                throw new Exception("Invalid Name");

            if (string.IsNullOrEmpty(user.Email) || user.Email == "string")
                throw new Exception("Invalid Email");

            //user.Id = user.Name; 

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }


        public async Task<User> UpdateUserAsync(string id, User user)
        {
            var existing = await _context.Users.FindAsync(id);
            if (existing == null) return null;

            existing.Name = user.Name;
            existing.Password = user.Password;
            existing.Email = user.Email;
            existing.Gender = user.Gender;
            existing.Role = user.Role;
            existing.IsActive = user.IsActive;

            await _context.SaveChangesAsync();
            return existing;
        }




        public async Task<bool> DeleteUserAsync(string id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

      
    }
}
