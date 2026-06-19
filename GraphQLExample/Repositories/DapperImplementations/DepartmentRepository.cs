using GraphQLExample.DTOS;
using GraphQLExample.Repositories.Configuration;
using GraphQLExample.Repositories.Interfaces;
using GraphQLExample.Repositories.Models;
using System.Data;
using System.Linq;

namespace GraphQLExample.Repositories.DapperImplementations
{
    public class DepartmentRepository : DapperBase, IDepartmentRepository
    {
        public DepartmentRepository(IDbConfiguration dbConfiguration) : base(dbConfiguration)
        { }

        public async Task<IEnumerable<DepartmentDto>> GetDepartmentsAsync()
        {
            var response = await ObtenerMultiplesListas(
                @"SELECT Id, Name FROM Departments;
                          SELECT Id, Name, Age, DeptId FROM Employees;",
                new string[] { nameof(Department), nameof(Employee) }
                );

            var departments = ((List<dynamic>)response[nameof(Department)]).Select(x => new Department
            {
                Id = x.Id,
                Name = x.Name,
            });

            var employees = ((List<dynamic>)(response[nameof(Employee)])).Select(x => new Employee
            {
                Id = x.Id,
                Name = x.Name,
                Age = x.Age,
                DeptId = x.DeptId,
            });

            var result = departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Employees = employees.Where(e => e.DeptId == d.Id)
                                     .Select(e => new EmployeeDto
                                     {
                                         Id = e.Id,
                                         Name = e.Name,
                                         Age = e.Age,
                                     })
            });

            return result;
        }

        public async Task<DepartmentDto> GetDepartmentByIdAsync(int id)
        {
            var response = await ObtenerMultiplesListas(
            "SELECT Id, Name FROM Departments WHERE Id = @Id; SELECT Id, Name, Age, DeptId FROM Employees WHERE DeptId = @Id;",
            new string[] { nameof(Department), nameof(Employee) },
            new { Id = id });

            var department = ((List<dynamic>)response[nameof(Department)])
                .Select(x => new Department
                {
                    Id = x.Id,
                    Name = x.Name,
                })
                .FirstOrDefault();

            var employees = ((List<dynamic>)(response[nameof(Employee)])).Select(x => new Employee
            {
                Id = x.Id,
                Name = x.Name,
                Age = x.Age,
                DeptId = x.DeptId,
            });

            var result = new DepartmentDto
            {
                Id = id,
                Name = department.Name,
                Employees = employees.Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Age = e.Age,
                })
            };

            return result;
        }
    }
}
