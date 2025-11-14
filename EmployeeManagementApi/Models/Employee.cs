using System;
using System.Collections.Generic;

namespace EmployeeManagementApi.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string Name { get; set; } = null!;

    public int DepartmentId { get; set; }

    public DateOnly JoinDate { get; set; }

    public decimal Salary { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual Department Department { get; set; } = null!;
}
