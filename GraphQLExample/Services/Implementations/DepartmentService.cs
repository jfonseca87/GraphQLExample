using GraphQLExample.DTOS;
using GraphQLExample.Repositories.Interfaces;
using GraphQLExample.Services.Interfaces;

namespace GraphQLExample.Services.Implementations
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<IEnumerable<DepartmentDto>> GetDepartmentsAsync()
            => await _departmentRepository.GetDepartmentsAsync();

        public async Task<DepartmentDto> GetDepartmentByIdAsync(int id)
            => await _departmentRepository.GetDepartmentByIdAsync(id);
    }
}
