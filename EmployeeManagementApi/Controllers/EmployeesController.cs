using EmployeeManagementApi.Models.DTOS;
using EmployeeManagementApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;
        public EmployeesController(IEmployeeRepository repo)
        {
            _repo = repo;
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _repo.GetEmployeesAsync();
            return Ok(list);
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] EmployeeCreateDto dto)
        {
            if (dto == null) return BadRequest();
            var newId = await _repo.AddEmployeeAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = newId }, new { newId });
        }
    }
}
