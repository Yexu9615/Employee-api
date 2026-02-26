using EmployeeApi.Models;

namespace EmployeeApi.Services;

public interface IEmployeeService
{
     Task<IEnumerable<EmployeeResponse>> GetAllEmployeesAsync();
    Task<EmployeeResponse> GetEmployeeByIdAsync(Guid id);

    Task<EmployeeResponse> AddEmployeeAsync(EmployeeRequest employeeRequest);

     Task DeactivateEmployeeAsync(Guid id);



}
