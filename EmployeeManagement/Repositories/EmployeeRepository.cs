using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Repositories
{
    public class EmployeeRepository: IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context) => _context = context;
        public IEnumerable<Employee> GetAll() =>
        _context.Employees.AsNoTracking().ToList();
        public Employee? GetById(int id) => _context.Employees.Find(id);
        public void Add(Employee emp) => _context.Employees.Add(emp);
        public void Update(Employee emp) => _context.Employees.Update(emp);
        public void Delete(int id)
        {
            var e = GetById(id);
            if (e != null) _context.Employees.Remove(e);
        }
        public void Save() => _context.SaveChanges();

    }
}
