using Dapper;
using EmployeeManagementApi.Models.DTOS;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagementApi.Repositories.Implement
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConfiguration _config;
        private readonly string _conn;


        public EmployeeRepository(IConfiguration config)
        {
            _config = config;
            _conn = _config.GetConnectionString("DefaultConnection");
        }


        public async Task<IEnumerable<EmployeeDto>> GetEmployeesAsync()
        {
            using var connection = new SqlConnection(_conn);
            await connection.OpenAsync();
            var list = await connection.QueryAsync<EmployeeDto>("sp_GetEmployees", commandType: CommandType.StoredProcedure);
            return list;
        }


        public async Task<int> AddEmployeeAsync(EmployeeCreateDto dto)
        {
            using var connection = new SqlConnection(_conn);
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@Name", dto.Name);
            parameters.Add("@DepartmentID", dto.DepartmentID);
            parameters.Add("@JoinDate", dto.JoinDate);
            parameters.Add("@Salary", dto.Salary);


            var id = await connection.ExecuteScalarAsync<int>("sp_AddEmployee", parameters, commandType: CommandType.StoredProcedure);
            return id;
        }
    }
}
