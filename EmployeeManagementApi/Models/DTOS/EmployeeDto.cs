namespace EmployeeManagementApi.Models.DTOS
{
    public class EmployeeDto
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; } = default!;
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = default!;
        public DateTime JoinDate { get; set; }
        public decimal Salary { get; set; }
    }
}
