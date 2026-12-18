using System.Collections.Generic;
using WebRideSharing.Data;
using WebRideSharing.Models;
using WebRideSharing.Interface;
using System.Linq;

namespace WebRideSharing.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public User GetUser(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            var Email = email.Trim().ToLower();
            var Password = password.Trim();
            return _context.Users.Where(u => u.Email == email && u.Password == password).FirstOrDefault();
        }

        public List<User> GetUsers()
        {
            return _context.Users.ToList();
        }

        public void UpdateUser(User user)
        {
            _context.Users.Update(user);
            _context.SaveChanges();
        }
    }
}