using EmployeeApi.Repositories;
using EmployeeApi.Models;
using EmployeeApi.Mappings;
using EmployeeApi.Exceptions;
namespace EmployeeApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
        public async Task<IEnumerable<EmployeeResponse>> GetAllEmployeesAsync()
        {
            IEnumerable<Employee> entities = await _employeeRepository.ListAllAsync();
            return entities.Select(e => e.ToResponse());

        }
        public async Task<EmployeeResponse> AddEmployeeAsync(EmployeeRequest employeeRequest)
        {

            Employee? existingEmployee = await _employeeRepository.GetByEmailAsync(employeeRequest.Email);
            if (existingEmployee != null)
            {
                if (existingEmployee.IsActive)
                    throw new BusinessException("An employee with this email already exists.", 409);

                existingEmployee.Activate(employeeRequest.FirstName, employeeRequest.LastName);
                Employee? updatedEmployee = await _employeeRepository.UpdateAsync(existingEmployee);

                return updatedEmployee != null ? updatedEmployee.ToResponse() : throw new InvalidOperationException("Failed to activate employee record.");
            }

            Employee entity = employeeRequest.ToEntity();

            Employee? createdEntity = await _employeeRepository.AddAsync(entity);

            if (createdEntity == null)
                throw new InvalidOperationException("Failed to add employee");
            return createdEntity.ToResponse();
        }

        public async Task<EmployeeResponse> GetEmployeeByIdAsync(Guid id)
        {
            Employee? employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new BusinessException($"Employee with ID {id} was not found.", 404);
            return employee.ToResponse();
        }
        public async Task DeactivateEmployeeAsync(Guid id)
        {
            Employee? employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new BusinessException("The employee does not exist", 404);

            if (!employee.IsActive)
                throw new BusinessException("The employee has already been deactivated", 400);
            employee.Deactivate();
            Employee? result = await _employeeRepository.UpdateAsync(employee);
            if( result ==null)
                throw new InvalidOperationException("Failed to deactivate employee");
        
        }
    }
}
