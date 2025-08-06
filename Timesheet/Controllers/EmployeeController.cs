using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Model;
using Microsoft.AspNetCore.Identity.Data;
using Timesheetproj.Model;
using Newtonsoft.Json;

namespace Timesheet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public EmployeeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("addEmployee")]
        public IActionResult AddEmployee([FromBody] Employee emp)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Employee_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@ROLE_ID", emp.RoleId);
                cmd.Parameters.AddWithValue("@EMP_CODE", emp.EmpCode);
                cmd.Parameters.AddWithValue("@EMP_NAME", emp.EmpName);
                cmd.Parameters.AddWithValue("@EMP_MOBILE_NO", emp.EmpMobileNo);
                cmd.Parameters.AddWithValue("@EMP_EMAIL_ID", emp.EmpEmailId);
                cmd.Parameters.AddWithValue("@EMP_PASSWORD", emp.EmpPassword ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CREATED_BY", emp.CreatedBy ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", emp.IsActive);
                cmd.Parameters.AddWithValue("@LINE_MANAGER_ID", emp.LineManagerId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@LINE_MANAGER_EMAIL_ID", emp.LineManagerEmailId ?? (object)DBNull.Value);

                int result = cmd.ExecuteNonQuery();
                return result > 0
                    ? Ok(new { success = true, message = "Employee added successfully" })
                    : BadRequest(new { success = false, message = "Failed to add employee" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpGet("getAllEmployees")]
        public IActionResult GetAllEmployees(int pageNumber , int pageSize )
        {
            List<Employee> employees = new();
            int totalCount = 0;

            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Employee_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "GET");
                cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    employees.Add(new Employee
                    {
                        EmpId = Convert.ToInt32(reader["EMP_ID"]),
                        RoleId = Convert.ToInt32(reader["ROLE_ID"]),
                        RoleName = reader["ROLE_NAME"].ToString(),
                        EmpCode = reader["EMP_CODE"].ToString(),
                        EmpName = reader["EMP_NAME"].ToString(),
                        EmpMobileNo = Convert.ToInt64(reader["EMP_MOBILE_NO"]),
                        EmpEmailId = reader["EMP_EMAIL_ID"].ToString(),
                        EmpPassword = reader["EMP_PASSWORD"]?.ToString(),
                        CreatedBy = reader["CREATED_BY"]?.ToString(),
                        CreatedDate = reader["CREATED_DATE"] as DateTime?,
                        UpdatedBy = reader["UPDATED_BY"]?.ToString(),
                        UpdatedDate = reader["UPDATED_DATE"] as DateTime?,
                        IsActive = Convert.ToBoolean(reader["IS_ACTIVE"]),
                        LineManagerId = reader["LINE_MANAGER_ID"] as int?,
                        LineManagerName = reader["managerName"].ToString(),
                        LineManagerEmailId = reader["managerEmail"]?.ToString(),
                        EmpLastLogin = reader["EMP_LAST_LOGIN"] as DateTime?
                    });
                }

                // Move to second result set (TotalCount)
                if (reader.NextResult() && reader.Read())
                {
                    totalCount = Convert.ToInt32(reader["TotalCount"]);
                }

                return Ok(new
                {
                    data = employees,
                    totalCount = totalCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }
        [HttpGet("getEmployeeById/{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            Employee? emp = null;

            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Employee_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "GETBYID");
                cmd.Parameters.AddWithValue("@EMP_ID", id);

                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    emp = new Employee
                    {
                        EmpId = Convert.ToInt32(reader["EMP_ID"]),
                        RoleId = Convert.ToInt32(reader["ROLE_ID"]),
                        EmpCode = reader["EMP_CODE"].ToString(),
                        EmpName = reader["EMP_NAME"].ToString(),
                        EmpMobileNo = Convert.ToInt64(reader["EMP_MOBILE_NO"]),
                        EmpEmailId = reader["EMP_EMAIL_ID"].ToString(),
                        EmpPassword = reader["EMP_PASSWORD"]?.ToString(),
                        CreatedBy = reader["CREATED_BY"]?.ToString(),
                        CreatedDate = reader["CREATED_DATE"] as DateTime?,
                        UpdatedBy = reader["UPDATED_BY"]?.ToString(),
                        UpdatedDate = reader["UPDATED_DATE"] as DateTime?,
                        IsActive = Convert.ToBoolean(reader["IS_ACTIVE"]),
                        LineManagerName = reader["managerName"].ToString(),
                        LineManagerId = reader["LINE_MANAGER_ID"] as int?,
                        LineManagerEmailId = reader["LINE_MANAGER_EMAIL_ID"]?.ToString(),
                        EmpLastLogin = reader["EMP_LAST_LOGIN"] as DateTime?
                    };
                }

                return emp != null
                    ? Ok(emp)
                    : NotFound(new { success = false, message = "Employee not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPut("updateEmployee")]
        public IActionResult UpdateEmployee([FromBody] Employee emp)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Employee_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "UPDATE");
                cmd.Parameters.AddWithValue("@EMP_ID", emp.EmpId);
                cmd.Parameters.AddWithValue("@ROLE_ID", emp.RoleId);
                cmd.Parameters.AddWithValue("@EMP_CODE", emp.EmpCode);
                cmd.Parameters.AddWithValue("@EMP_NAME", emp.EmpName);
                cmd.Parameters.AddWithValue("@EMP_MOBILE_NO", emp.EmpMobileNo);
                cmd.Parameters.AddWithValue("@EMP_EMAIL_ID", emp.EmpEmailId);
                cmd.Parameters.AddWithValue("@EMP_PASSWORD", emp.EmpPassword ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@UPDATED_BY", emp.UpdatedBy ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", emp.IsActive);
                cmd.Parameters.AddWithValue("@LINE_MANAGER_ID", emp.LineManagerId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@LINE_MANAGER_EMAIL_ID", emp.LineManagerEmailId ?? (object)DBNull.Value);

                int result = cmd.ExecuteNonQuery();

                return result > 0
                    ? Ok(new { success = true, message = "Employee updated successfully" })
                    : NotFound(new { success = false, message = "Employee not found or not updated" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPut("deleteEmployee/{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();

                using SqlCommand cmd = new SqlCommand("sp_Employee_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Set parameters for soft delete
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@EMP_ID", id);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok(new { success = true, message = "Employee deleted (soft delete) successfully." });
                }
                else
                {
                    return NotFound(new { success = false, message = "Employee not found." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Internal server error: " + ex.Message });
            }
        }

        [HttpPost("login")]
        public IActionResult Login(Timesheetproj.Model.LoginRequest loginRequest)
        {
            LoginResponse loginResponse = null;

            using SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            con.Open();

            SqlCommand cmd = new SqlCommand("sp_LoginRoleFun", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@emailID", loginRequest.Email);
            cmd.Parameters.AddWithValue("@password", loginRequest.Password);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (loginResponse == null)
                {
                    loginResponse = new LoginResponse
                    {
                        EmpId = Convert.ToInt32(reader["EMP_ID"]),
                        EmpName = reader["EMP_NAME"].ToString(),
                        EmpEmailId = reader["EMP_EMAIL_ID"].ToString(),
                        EmpMobileNo = Convert.ToInt64(reader["EMP_MOBILE_NO"]),
                        RoleId = Convert.ToInt32(reader["ROLE_ID"]),
                        RoleName = reader["ROLE_NAME"].ToString(),
                        functions = new List<Function>()
                    };
                }

                loginResponse.functions.Add(new Function
                {
                    FUN_ID = Convert.ToInt32(reader["FUN_ID"]),
                    FUN_NAME = reader["FUN_NAME"].ToString()
                });
            }

            if (loginResponse != null)
            {
                HttpContext.Session.SetString("user", JsonConvert.SerializeObject(loginResponse));
                HttpContext.Session.SetString("role", loginResponse.RoleName ?? "");
                HttpContext.Session.SetString("email", loginResponse.EmpEmailId ?? "");

                return Ok(loginResponse);
            }
            else
            {
                return Unauthorized("Invalid credentials");
            }
        }


        [HttpGet("get-session-user")]
        public IActionResult GetSessionUser()
        {
            var sessionUser = HttpContext.Session.GetString("user");
            if (sessionUser != null)
            {
                var user = JsonConvert.DeserializeObject<LoginResponse>(sessionUser);
                return Ok(user);
            }
            return Unauthorized("Session expired");
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok("Logged out");
        }


    }

}
