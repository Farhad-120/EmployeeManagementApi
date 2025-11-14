using EmployeeManagementApi.Models.DTOS;

namespace EmployeeManagementApi.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<EmployeeDto>> GetEmployeesAsync();
        Task<int> AddEmployeeAsync(EmployeeCreateDto dto);
    }
}
