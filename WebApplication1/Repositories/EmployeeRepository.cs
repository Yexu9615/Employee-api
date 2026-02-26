using EmployeeApi.Models;
using System.Collections.Concurrent;

namespace EmployeeApi.Repositories
{
#pragma warning disable CS1998
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ConcurrentDictionary<Guid, Employee> _employees = new();

        public async Task<IEnumerable<Employee>> ListAllAsync() {
            return _employees.Values.Where(e=>e.IsActive).ToList();

        }
        public async Task<Employee?> GetByIdAsync(Guid id)
        {
            _employees.TryGetValue(id, out var employee);
            if (employee != null && !employee.IsActive)
                return null;
            
            return employee;

        }
        public async Task<Employee?> AddAsync(Employee e)
        {
            bool success = _employees.TryAdd(e.Id, e);

            return success ? e : null;
        }


        public async Task<Employee?> UpdateAsync(Employee newProfile)
        {
            if (!_employees.ContainsKey(newProfile.Id))
               return null;
            
            _employees[newProfile.Id] = newProfile;

            return newProfile;


        }

        public async Task<Employee?> GetByEmailAsync(string email)
        {
            return _employees.Values.FirstOrDefault(e => e.Email == email);
        }
        public async Task<bool> EmailAlreadyExistsAsync(string email)
        {
            return _employees.Values.Any(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }
        
    }
    #pragma warning disable CS1998
}
