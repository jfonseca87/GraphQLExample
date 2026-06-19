using GraphQL.Types;

namespace GraphQLExample.GraphQL
{
    public class AppSchema : Schema
    {
        public AppSchema(IServiceProvider serviceProvider) : base(serviceProvider)
        {
            Query = serviceProvider.GetRequiredService<EmployeesQuery>();
        }
    }

    public class DepartmentsSchema : Schema
    {
        public DepartmentsSchema(IServiceProvider serviceProvider) : base(serviceProvider)
        {
            Query = serviceProvider.GetRequiredService<DepartmentsQuery>();
        }
    }

    public class  EmployeesSchema: Schema
    {
        public EmployeesSchema(IServiceProvider serviceProvider) : base(serviceProvider)
        {
            Query = serviceProvider.GetRequiredService<EmployeesQuery>();
        }
    }
}
