using Dapper;
using EmployeeMangement_PlayOn.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeMangement_PlayOn.Repositories
{
    public class DapperRepository
    {
        private readonly IConfiguration _config;
        private readonly string _connectionString;

        public DapperRepository(IConfiguration config)
        {
            _config = config;
            _connectionString = _config.GetConnectionString("DefaultConnection");
        }

        private IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);

        public async Task<IEnumerable<EmployeeDto>> GetEmployeesAsync()
        {
            using var conn = CreateConnection();
            return await conn.QueryAsync<EmployeeDto>("sp_GetEmployees",
                commandType: CommandType.StoredProcedure);
        }
        public async Task<IEnumerable<Department>> GetDeptsAsync()
        {
            using var conn = CreateConnection();
            return await conn.QueryAsync<Department>("sp_GetDepartments",
                commandType: CommandType.StoredProcedure);
        }

        public async Task<int> AddEmployeeAsync(Employee employee)
        {
            using var conn = CreateConnection();
            var parameters = new
            {
                employee.Name,
                employee.DepartmentID,
                employee.JoinDate,
                employee.Salary
            };
            return await conn.ExecuteAsync("sp_AddEmployee", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<AttendanceSummaryDto>> GetAttendanceSummaryAsync(DateTime start, DateTime end)
        {
            using var conn = CreateConnection();
            var parameters = new { StartDate = start, EndDate = end };
            return await conn.QueryAsync<AttendanceSummaryDto>("sp_GetEmployeeAttendance",
                parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> AddAttendanceAsync(IEnumerable<AttendanceInsertDto> attendanceList)
        {
            using var conn = CreateConnection();

            var table = new DataTable();
            table.Columns.Add("EmployeeID", typeof(int));
            table.Columns.Add("AttendanceDate", typeof(DateTime));
            table.Columns.Add("Status", typeof(string));

            foreach (var record in attendanceList)
            {
                table.Rows.Add(record.EmployeeID, record.AttendanceDate, record.Status);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@AttendanceRecords", table.AsTableValuedParameter("AttendanceTableType"));

            return await conn.ExecuteAsync("sp_AddAttendance", parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
