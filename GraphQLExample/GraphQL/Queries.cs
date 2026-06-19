using GraphQLExample.GraphQL.Types;
using GraphQLExample.Services.Interfaces;

namespace GraphQLExample.GraphQL;

public class DepartmentsQuery : ObjectGraphType
{
    [Obsolete]
    public DepartmentsQuery(IDepartmentService departmentService)
    {
        Field<ListGraphType<DepartmentType>>(
            name: "departments",
            resolve: context => departmentService.GetDepartmentsAsync()
        );
        //Field<DepartmentType>(
        //    name: "department",
        //    arguments: new QueryArguments(new QueryArgument<IntGraphType> { Name = "id" }),
        //    resolve: context => departmentService.GetDepartmentByIdAsync(context.GetArgument<int>("id"))
        //);
    }
}

public class EmployeesQuery : ObjectGraphType
{
    [Obsolete]
    public EmployeesQuery(IEmployeeService employeeService)
    {
        Field<ListGraphType<EmployeeType>>(
            name: "employees",
            resolve: context => employeeService.GetAllEmployeesWithDepartmentAsync()
        );
        Field<EmployeeType>(
            name: "employee",
            arguments: new QueryArguments(new QueryArgument<IntGraphType> { Name = "id" }),
            resolve: context => employeeService.GetEmployeeByIdAsync(context.GetArgument<int>("id"))
        );
    }
}
