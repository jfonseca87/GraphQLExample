using GraphQLExample.DTOS;

namespace GraphQLExample.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<DepartmentDto> GetDepartmentByIdAsync(int id);
        Task<IEnumerable<DepartmentDto>> GetDepartmentsAsync();
    }
}