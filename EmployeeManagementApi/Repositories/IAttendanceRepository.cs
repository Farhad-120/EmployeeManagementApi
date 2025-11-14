using EmployeeManagementApi.Models.DTOS;

namespace EmployeeManagementApi.Repositories
{
    public interface IAttendanceRepository
    {
        Task<IEnumerable<AttendanceSummaryDto>> GetAttendanceSummaryAsync(DateTime start, DateTime end);
        Task AddAttendanceAsync(IEnumerable<AttendanceRecordDto> records);
    }
}
