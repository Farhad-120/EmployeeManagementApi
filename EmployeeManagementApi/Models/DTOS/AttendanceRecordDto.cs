namespace EmployeeManagementApi.Models.DTOS
{
    public class AttendanceRecordDto
    {
        public int EmployeeId { get; set; }   // 
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; }
    }
}
