using EmployeeApi.Models;
namespace EmployeeApi.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> ListAllAsync();
        Task<Employee?> AddAsync(Employee e);

        Task<Employee?> UpdateAsync(Employee newProfile);

        Task<bool> EmailAlreadyExistsAsync(string email);
        Task<Employee?> GetByIdAsync(Guid id);
        Task<Employee?> GetByEmailAsync(string email);


    }
}
