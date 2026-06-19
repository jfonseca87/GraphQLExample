using GraphQL;
using GraphQL.Types;
using GraphQLExample.GraphQL;
using GraphQLExample.GraphQL.Types;
using GraphQLExample.Repositories.Configuration;
using GraphQLExample.Repositories.DapperImplementations;
using GraphQLExample.Repositories.Interfaces;
using GraphQLExample.Services.Implementations;
using GraphQLExample.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IDbConfiguration, DbConfiguration>();
builder.Services.AddTransient<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddTransient<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddTransient<IDepartmentService, DepartmentService>();
builder.Services.AddTransient<IEmployeeService, EmployeeService>();

// Add GraphQL types, queries, mutations and schemas to the DI container.
// builder.Services.AddSingleton<DepartmentType>();
builder.Services.AddSingleton<EmployeeType>();
//builder.Services.AddSingleton<DepartmentsQuery>();
builder.Services.AddSingleton<EmployeesQuery>();
builder.Services.AddSingleton<ISchema, AppSchema>();
//builder.Services.AddSingleton<ISchema, EmployeesSchema>();

builder.Services.AddGraphQL(options => 
{
    options.AddApolloTracing(true);
    options.AddSystemTextJson();
});


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseAuthorization();

app.MapControllers();

app.UseGraphQL<ISchema>();

app.Run();
