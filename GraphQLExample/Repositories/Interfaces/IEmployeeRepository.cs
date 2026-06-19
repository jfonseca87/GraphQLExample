using GraphQLExample.DTOS;

namespace GraphQLExample.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesWithDepartmentAsync();
        Task<EmployeeDto> GetEmployeeByIdAsync(int empId);
    }
}