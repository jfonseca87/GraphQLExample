using GraphQLExample.DTOS;
using GraphQLExample.Repositories.Interfaces;
using GraphQLExample.Repositories.Models;
using GraphQLExample.Services.Interfaces;

namespace GraphQLExample.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesWithDepartmentAsync()
            => await _employeeRepository.GetAllEmployeesWithDepartmentAsync();

        public async Task<EmployeeDto> GetEmployeeByIdAsync(int id)
            => await _employeeRepository.GetEmployeeByIdAsync(id);
    }
}
