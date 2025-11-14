namespace EmployeeManagementApi.Models.DTOS
{
    public class AttendanceSummaryDto
    {
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; } = default!;
        public string DepartmentName { get; set; } = default!;
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
    }
}
