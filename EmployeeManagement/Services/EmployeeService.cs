using EmployeeManagement.Models;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo) => _repo = repo;
        public IEnumerable<Employee> GetEmployees() => _repo.GetAll();
        public Employee? GetEmployee(int id) => _repo.GetById(id);
        public void AddEmployee(Employee emp) { _repo.Add(emp); _repo.Save(); }
        public void UpdateEmployee(Employee emp)
        {
            _repo.Update(emp);
            _repo.Save();
        }
        public void DeleteEmployee(int id) { _repo.Delete(id); _repo.Save(); }

    }
}
