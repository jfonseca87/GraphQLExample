using GraphQL.Types;
using GraphQLExample.DTOS;

namespace GraphQLExample.GraphQL.Types;

public class DepartmentType : ObjectGraphType<DepartmentDto>
{
    public DepartmentType()
    {
        Field(x => x.Id);
        Field(x => x.Name);
        Field(x => x.Employees);
    }
}
