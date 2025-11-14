namespace EmployeeManagementApi.Models.DTOS
{
    public class EmployeeCreateDto
    {
        public string Name { get; set; } = default!;
        public int DepartmentID { get; set; }
        public DateTime JoinDate { get; set; }
        public decimal Salary { get; set; }
    }
}
