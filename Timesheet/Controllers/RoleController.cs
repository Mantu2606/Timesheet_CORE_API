using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Model;

namespace Timesheet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public RoleController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("addRole")]
        public IActionResult AddRole([FromBody] Role role)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Role_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@ROLE_CODE", role.RoleCode);
                cmd.Parameters.AddWithValue("@ROLE_NAME", role.RoleName);
                cmd.Parameters.AddWithValue("@CREATED_BY", role.CreatedBy ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", role.IsActive);

                int result = cmd.ExecuteNonQuery();

                return result > 0
                    ? Ok(new { success = true, message = "Role added successfully" })
                    : BadRequest(new { success = false, message = "Failed to add role" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpGet("getAllRoles")]
        public IActionResult GetAllRoles()
        {
            List<Role> roles = new();

            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Role_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "GET");

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    roles.Add(new Role
                    {
                        RoleId = Convert.ToInt32(reader["ROLE_ID"]),
                        RoleCode = reader["ROLE_CODE"].ToString(),
                        RoleName = reader["ROLE_NAME"].ToString(),
                        CreatedBy = reader["CREATED_BY"]?.ToString(),
                        CreatedDate = reader["CREATED_DATE"] as DateTime?,
                        UpdatedBy = reader["UPDATED_BY"]?.ToString(),
                        UpdatedDate = reader["UPDATED_DATE"] as DateTime?,
                        IsActive = Convert.ToBoolean(reader["IS_ACTIVE"])
                    });
                }

                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpGet("getRoleById/{id}")]
        public IActionResult GetRoleById(int id)
        {
            Role? role = null;

            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Role_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "GETBYID");
                cmd.Parameters.AddWithValue("@ROLE_ID", id);

                using SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    role = new Role
                    {
                        RoleId = Convert.ToInt32(reader["ROLE_ID"]),
                        RoleCode = reader["ROLE_CODE"].ToString(),
                        RoleName = reader["ROLE_NAME"].ToString(),
                        CreatedBy = reader["CREATED_BY"]?.ToString(),
                        CreatedDate = reader["CREATED_DATE"] as DateTime?,
                        UpdatedBy = reader["UPDATED_BY"]?.ToString(),
                        UpdatedDate = reader["UPDATED_DATE"] as DateTime?,
                        IsActive = Convert.ToBoolean(reader["IS_ACTIVE"])
                    };
                }

                return role != null
                    ? Ok(role)
                    : NotFound(new { success = false, message = "Role not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPut("updateRole")]
        public IActionResult UpdateRole([FromBody] Role role)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Role_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "UPDATE");
                cmd.Parameters.AddWithValue("@ROLE_ID", role.RoleId);
                cmd.Parameters.AddWithValue("@ROLE_CODE", role.RoleCode);
                cmd.Parameters.AddWithValue("@ROLE_NAME", role.RoleName);
                cmd.Parameters.AddWithValue("@UPDATED_BY", role.UpdatedBy ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", role.IsActive);

                int result = cmd.ExecuteNonQuery();

                return result > 0
                    ? Ok(new { success = true, message = "Role updated successfully" })
                    : NotFound(new { success = false, message = "Role not found or not updated" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpDelete("deleteRole/{id}")]
        public IActionResult DeleteRole(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                conn.Open();
                using SqlCommand cmd = new SqlCommand("sp_Role_CRUD", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@ROLE_ID", id);

                int result = cmd.ExecuteNonQuery();

                return result > 0
                    ? Ok(new { success = true, message = "Role deleted successfully" })
                    : NotFound(new { success = false, message = "Role not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }
    }

}
