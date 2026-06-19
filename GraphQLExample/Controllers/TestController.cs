using GraphQLExample.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GraphQLExample.Controllers;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    private readonly IEmployeeService employeeService;
    private readonly IDepartmentService departmentService;

    public TestController(IEmployeeService employeeService, IDepartmentService departmentService)
    {
        this.employeeService = employeeService;
        this.departmentService = departmentService;
    }

    [HttpGet("deps")]
    public async Task<IActionResult> GetDepartmentsAsync()
        => Ok(await departmentService.GetDepartmentsAsync());

    [HttpGet("deps/{id}")]
    public async Task<IActionResult> GetDepartmentByIdAsync(int id)
        => Ok(await departmentService.GetDepartmentByIdAsync(id));

    [HttpGet("emp")]
    public async Task<IActionResult> GetAllEmployeesWithDepartmentAsync()
        => Ok(await employeeService.GetAllEmployeesWithDepartmentAsync());

    [HttpGet("emp/{id}")]
    public async Task<IActionResult> GetEmployeeByIdAsync(int id)
        => Ok(await employeeService.GetEmployeeByIdAsync(id));
}
