using Dapper;
using EmployeeManagementApi.Models.DTOS;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagementApi.Repositories.Implement
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly IConfiguration _config;
        private readonly string _conn;


        public AttendanceRepository(IConfiguration config)
        {
            _config = config;
            _conn = _config.GetConnectionString("DefaultConnection");
        }


        public async Task<IEnumerable<AttendanceSummaryDto>> GetAttendanceSummaryAsync(DateTime start, DateTime end)
        {
            using var connection = new SqlConnection(_conn);
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@StartDate", start.Date);
            parameters.Add("@EndDate", end.Date);
            var list = await connection.QueryAsync<AttendanceSummaryDto>("sp_GetEmployeeAttendance", parameters, commandType: CommandType.StoredProcedure);
            return list;
        }


        //public async Task AddAttendanceAsync(IEnumerable<AttendanceRecordDto> records)
        //{
        //    var dt = new DataTable();
        //    dt.Columns.Add("EmployeeID", typeof(int));
        //    dt.Columns.Add("AttendanceDate", typeof(DateTime));
        //    dt.Columns.Add("Status", typeof(string));


        //    foreach (var r in records)
        //    {
        //        dt.Rows.Add(r.EmployeeID, r.AttendanceDate.Date, r.Status);
        //    }


        //    using var connection = new SqlConnection(_conn);
        //    await connection.OpenAsync();


        //    using var cmd = new SqlCommand("sp_AddAttendance", connection);
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    var p = cmd.Parameters.AddWithValue("@AttendanceRecords", dt);
        //    p.SqlDbType = SqlDbType.Structured;
        //    p.TypeName = "dbo.AttendanceTableType";


        //    await cmd.ExecuteNonQueryAsync();
        //}
        public async Task AddAttendanceAsync(IEnumerable<AttendanceRecordDto> records)
        {
            var dt = new DataTable();
            dt.Columns.Add("EmployeeID", typeof(int));
            dt.Columns.Add("AttendanceDate", typeof(DateTime));
            dt.Columns.Add("Status", typeof(string));

            foreach (var r in records)
            {
                // এখানে DTO -> Table Value Parameter এ map করানো হচ্ছে
                dt.Rows.Add(r.EmployeeId, r.AttendanceDate.Date, r.Status);
            }

            using var connection = new SqlConnection(_conn);
            await connection.OpenAsync();

            using var cmd = new SqlCommand("sp_AddAttendance", connection);
            cmd.CommandType = CommandType.StoredProcedure;

            var p = cmd.Parameters.AddWithValue("@AttendanceRecords", dt);
            p.SqlDbType = SqlDbType.Structured;
            p.TypeName = "dbo.AttendanceTableType";

            await cmd.ExecuteNonQueryAsync();
        }

    }
}
