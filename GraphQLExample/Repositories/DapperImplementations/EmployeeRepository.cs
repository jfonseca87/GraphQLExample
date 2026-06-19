using GraphQLExample.DTOS;
using GraphQLExample.Repositories.Configuration;
using GraphQLExample.Repositories.Interfaces;
using System.Data;

namespace GraphQLExample.Repositories.DapperImplementations
{
    public class EmployeeRepository : DapperBase, IEmployeeRepository
    {
        public EmployeeRepository(IDbConfiguration dbConfiguration) : base(dbConfiguration)
        { }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesWithDepartmentAsync() =>
            await ObtenerListaAsync<EmployeeDto>(
                @"SELECT a.Id, a.Name, a.Age, b.Name as DepartmentName
                          FROM Employees a
                          INNER JOIN Departments b ON a.DeptId = b.Id",
                CommandType.Text
                );

        public async Task<EmployeeDto> GetEmployeeByIdAsync(int empId) =>
            await ObtenerObjetoAsync<EmployeeDto>(
                @"SELECT a.Id, a.Name, a.Age, b.Name as DepartmentName
                          FROM Employees a
                          INNER JOIN Departments b ON a.DeptId = b.Id
                          WHERE a.Id = @Id",
                CommandType.Text,
                new { Id = empId }
            );
    }
}
