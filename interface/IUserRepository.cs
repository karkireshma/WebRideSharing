using System.Collections.Generic;
using WebRideSharing.Models;
using WebRideSharing.Models;

namespace WebRideSharing.Interface
{
    public interface IUserRepository
    {
        void AddUser(User user);
        void UpdateUser(User user);
        User GetUser(string email, string password);
        List<User> GetUsers();
    }
}