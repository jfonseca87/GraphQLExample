using GraphQL.Types;
using GraphQLExample.DTOS;

namespace GraphQLExample.GraphQL.Types;

public class EmployeeType : ObjectGraphType<EmployeeDto>
{
    public EmployeeType() 
    {
        Field(x => x.Id);
        Field(x => x.Name);
        Field(x => x.Age);
        Field(x => x.DepartmentName);
    }
}
