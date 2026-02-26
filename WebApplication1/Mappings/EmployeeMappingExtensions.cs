using EmployeeApi.Models;
namespace EmployeeApi.Mappings
{
    public static class EmployeeMappingExtensions
    {
        public static EmployeeResponse ToResponse(this Employee employeeEntity)
        {
            if (employeeEntity == null) throw new ArgumentNullException(nameof(employeeEntity));
            return new EmployeeResponse(
                employeeEntity.Id,
                employeeEntity.FirstName,
                employeeEntity.LastName,
                employeeEntity.Email,
                employeeEntity.CreatedAt,
               employeeEntity.UpdatedAt
            );
        }
        public static Employee ToEntity(this EmployeeRequest employeeRequest)
        {
            if (employeeRequest == null) throw new ArgumentNullException(nameof(employeeRequest));
            return new Employee
            {
                Id = Guid.NewGuid(),
                FirstName = employeeRequest.FirstName?.Trim() ?? string.Empty,
                LastName = employeeRequest.LastName?.Trim() ?? string.Empty,
                Email = employeeRequest.Email?.Trim() ?? string.Empty
            };
        }
    }
}
