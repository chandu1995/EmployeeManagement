using EmployeeManagement.Models;
using System;
using System.Collections.Generic;

namespace EmployeeManagement.Services
{
    public class UserService: IUserSevice
    {
        // Demo in-memory users.Replace with persistent store + hashed passwords in prod.
       private readonly List<AppUser> _users = new()
        {
            new AppUser { Username = "admin", PasswordHash = "admin123", Roles =new[]{ "Admin", "User" } },
            new AppUser { Username = "user", PasswordHash = "user123", Roles = new[]{ "User" } }
        };
       public AppUser? ValidateCredentials(string username, string password)
        => _users.FirstOrDefault(u => u.Username == username && u.PasswordHash
        == password);
    }
}
