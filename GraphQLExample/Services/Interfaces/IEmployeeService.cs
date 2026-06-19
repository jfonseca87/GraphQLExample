using GraphQLExample.DTOS;

namespace GraphQLExample.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesWithDepartmentAsync();
        Task<EmployeeDto> GetEmployeeByIdAsync(int id);
    }
}