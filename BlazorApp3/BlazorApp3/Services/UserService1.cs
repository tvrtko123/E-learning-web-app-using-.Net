using System.Linq;
using System.Threading.Tasks;
using BlazorApp3.Models;
using BlazorApp3.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp3.Services
{
    public class UserService1
    {
        private readonly ApplicationDbContext _context;

        public UserService1(ApplicationDbContext context)
        {
            _context = context;
        }

        public async System.Threading.Tasks.Task<User?> ValidateUserAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return user;
            }
            return null;
        }

        public async System.Threading.Tasks.Task RegisterUserAsync(User user)
        {
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task<User?> GetUserByIdAsync(string userId)
        {
            return await _context.Users.Include(u => u.UserInRoles)
                                       .FirstOrDefaultAsync(u => u.Iduser == userId);
        }
    }
}
