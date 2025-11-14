//using EmployeeManagementApi.Models.DTOS;
//using EmployeeManagementApi.Repositories;
//using Microsoft.AspNetCore.Mvc;

//namespace EmployeeManagementApi.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class AttendanceController : ControllerBase
//    {
//        private readonly IAttendanceRepository _repo;

//        public AttendanceController(IAttendanceRepository repo)
//        {
//            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
//        }


//        [HttpGet]
//        public async Task<IActionResult> Get([FromQuery] DateTime? start, [FromQuery] DateTime? end)
//        {
//            if (!start.HasValue || !end.HasValue)
//            {

//                return BadRequest(new { message = "Please provide start and end date as query parameters (YYYY-MM-DD)" });
//            }

//            try
//            {
//                var list = await _repo.GetAttendanceSummaryAsync(start.Value, end.Value);
//                return Ok(list); //
//            }
//            catch (Exception ex)
//            {

//                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
//            }
//        }


//        [HttpPost]
//        public async Task<IActionResult> Post([FromBody] List<AttendanceRecordDto> records)
//        {
//            if (records == null || !records.Any())
//            {
//                return BadRequest(new { message = "No attendance records provided" });
//            }

//            try
//            {
//                await _repo.AddAttendanceAsync(records);
//                return StatusCode(StatusCodes.Status201Created); 
//            }
//            catch (Exception ex)
//            {

//                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
//            }
//        }
//    }
//}
using EmployeeManagementApi.Models.DTOS;
using EmployeeManagementApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceRepository _repo;

        public AttendanceController(IAttendanceRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] DateTime? start, [FromQuery] DateTime? end)
        {
            if (!start.HasValue || !end.HasValue)
            {
                return BadRequest(new { message = "Please provide start and end date as query parameters (YYYY-MM-DD)" });
            }

            try
            {
                var list = await _repo.GetAttendanceSummaryAsync(start.Value, end.Value);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] List<AttendanceRecordDto> records)
        {
            if (records == null || !records.Any())
            {
                return BadRequest(new { message = "No attendance records provided" });
            }

            try
            {
                await _repo.AddAttendanceAsync(records);
                return StatusCode(StatusCodes.Status201Created, new { message = "Attendance records added successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
    }
}