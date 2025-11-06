using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IUserSevice
    {
        AppUser? ValidateCredentials(string username, string password);
    }
}
