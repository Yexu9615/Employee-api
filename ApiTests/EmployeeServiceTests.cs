using EmployeeApi.Exceptions;
using EmployeeApi.Models;
using EmployeeApi.Repositories;
using EmployeeApi.Services;
using Moq;
using FluentAssertions;
namespace ApiTests
{
    public class EmployeeServiceTests
    {
        private readonly Mock<IEmployeeRepository> _repoMock;
        private readonly EmployeeService _mockedService;

        public EmployeeServiceTests()
        {
            _repoMock = new Mock<IEmployeeRepository>();
            _mockedService = new EmployeeService(_repoMock.Object);
        }

        [Fact(DisplayName = "1. Add employee - should success when email does not exist")]
        public async Task AddEmployee_WhenEmailDoesNotExist_ShouldCreateSuccessfully()
        {
            // Arrange
            EmployeeRequest request = new EmployeeRequest("Test FirstName", "Test LastName", "test@test.com");
            _repoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
                     .ReturnsAsync((Employee)null);

            _repoMock.Setup(r => r.AddAsync(It.IsAny<Employee>()))
                     .ReturnsAsync((Employee e) => e);

            // Act
            EmployeeResponse result = await _mockedService.AddEmployeeAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(request.Email);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Once);
        }

        [Fact(DisplayName = "2. Add employee - should throw 409 when email already exists ")]
        public async Task AddEmployee_WhenEmailExistsAndActive_ShouldThrowConflict()
        {
            // Arrange
            EmployeeRequest request = new EmployeeRequest("testF", "testL", "exists@test.com");
            Employee existingEmployee = new Employee
            {
                FirstName = "testF",
                LastName = "testL",
                Email = "exists@test.com"
            };

            _repoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(existingEmployee);

            // Act
            var act = () => _mockedService.AddEmployeeAsync(request);

            // Assert
            await act.Should().ThrowAsync<BusinessException>()
                .Where(e => e.StatusCode == 409)
                .WithMessage("An employee with this email already exists.");
        }

        [Fact(DisplayName = "3. Add employee - should reactivate and update to new name")]
        public async Task AddEmployee_WhenEmailExistsButInactive_ShouldReactivate()
        {
            // Arrange
            EmployeeRequest request = new EmployeeRequest("New First Name", "TestL", "inactive@test.com");
            Employee inactiveEmployee = new Employee { FirstName = "Old First Name", Email = "inactive@test.com" };
            inactiveEmployee.Deactivate();

            _repoMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(inactiveEmployee);

            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Employee>())).ReturnsAsync((Employee e) => e);

            // Act
            EmployeeResponse result = await _mockedService.AddEmployeeAsync(request);

            // Assert
            result.FirstName.Should().Be("New First Name");
            _repoMock.Verify(r => r.UpdateAsync(It.Is<Employee>(e => e.IsActive)), Times.Once);
        }

        [Fact(DisplayName = "4. Get employee - Shoud throw 404 when id not found")]
        public async Task GetById_WhenNotFound_ShouldThrowNotFound()
        {
            // Arrange
            Guid id = Guid.NewGuid();
            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Employee)null);

            // Act
            var act = () => _mockedService.GetEmployeeByIdAsync(id);

            // Assert
            await act.Should().ThrowAsync<BusinessException>().Where(e => e.StatusCode == 404);
        }
        [Fact(DisplayName = "5. Get All employees - return a list of responses")]
        public async Task GetAllEmployees_ShouldReturnMappedResponses()
        {
            // Arrange 
            List<Employee> employees = new List<Employee>{
                new Employee { FirstName = "User1", Email = "u1@test.com" },
                new Employee { FirstName = "User2", Email = "u2@test.com" }
            };

            _repoMock.Setup(r => r.ListAllAsync()).ReturnsAsync(employees);

            // Act 
            IEnumerable<EmployeeResponse> result = await _mockedService.GetAllEmployeesAsync();

            // Assert
            result.Should().HaveCount(2);
            result.Should().Contain(r => r.FirstName == "User1");
            result.Should().Contain(r => r.FirstName == "User2");

            _repoMock.Verify(r => r.ListAllAsync(), Times.Once);
        }

        [Fact(DisplayName = "6. Get All employees - return an empty list when no one is active")]
        public async Task GetAllEmployees_WhenEmpty_ShouldReturnEmptyList()
        {
            // Arrange
            _repoMock.Setup(r => r.ListAllAsync()).ReturnsAsync(new List<Employee>());

            // Act
            IEnumerable<EmployeeResponse> result = await _mockedService.GetAllEmployeesAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
        [Fact(DisplayName = "7. Deactivate employee - set to inactive")]
        public async Task DeactivateEmployee_WhenActive_ShouldSetToInactive()
        {
            // Arrange
            Guid id = Guid.NewGuid();
            Employee existingEmployee = new Employee { Id = id, FirstName = "Test" };
            DateTime originalUpdateTime = existingEmployee.UpdatedAt;

            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existingEmployee);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Employee>())).ReturnsAsync((Employee e) => e);

            // Act
            await _mockedService.DeactivateEmployeeAsync(id);

            // Assert
            _repoMock.Verify(r => r.UpdateAsync(It.Is<Employee>(e => e.IsActive == false)), Times.Once);

            existingEmployee.UpdatedAt.Should().BeAfter(originalUpdateTime);
        }

        [Fact(DisplayName = "8. Deactivate employee - Should throw Bad Request when already inactive")]
        public async Task DeactivateEmployee_WhenAlreadyInactive_ShouldThrowBadRequest()
        {
            // Arrange
            Guid id = Guid.NewGuid();
            Employee inactiveEmployee = new Employee { Id = id };
            inactiveEmployee.Deactivate(); 

            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(inactiveEmployee);

            // Act
            var act = () => _mockedService.DeactivateEmployeeAsync(id);

            // Assert
            await act.Should().ThrowAsync<BusinessException>().Where(e => e.StatusCode == 400)
                .WithMessage("The employee has already been deactivated");
        }

        [Fact(DisplayName = "9. Deactivate Employee - id not found")]
        public async Task DeactivateEmployee_WhenNotFound_ShouldThrowNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();
            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Employee)null);

            // Act
            var act = () => _mockedService.DeactivateEmployeeAsync(id);

            // Assert
            await act.Should().ThrowAsync<BusinessException>().Where(e => e.StatusCode == 404);
        }

    }
}