using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Model;

namespace Timesheet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FunctionController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public FunctionController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        // ✅ Get All
        [HttpGet("getAllFunction")]
        public IActionResult GetAllFunctions()
        {
            List<Function> list = new List<Function>();

            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("sp_Functions_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GET");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Function
                    {
                        FUN_ID = Convert.ToInt32(reader["FUN_ID"]),
                        ROLE_ID = Convert.ToInt32(reader["ROLE_ID"]),
                        ROLE_NAME = reader["ROLE_NAME"].ToString(),
                        FUN_CODE = reader["FUN_CODE"].ToString(),
                        FUN_NAME = reader["FUN_NAME"].ToString(),
                        CREATED_BY = reader["CREATED_BY"].ToString(),
                        CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"]),
                        UPDATED_BY = reader["UPDATED_BY"]?.ToString(),
                        UPDATED_DATE = reader["UPDATED_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["UPDATED_DATE"]),
                        IS_ACTIVE = Convert.ToBoolean(reader["IS_ACTIVE"])
                    });
                }
            }

            return Ok(list);
        }

        // ✅ Get By ID
        [HttpGet("getFunctionById/{id}")]
        public IActionResult GetFunctionById(int id)
        {
            Function func = null;

            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("sp_Functions_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GETBYID");
                cmd.Parameters.AddWithValue("@FUN_ID", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    func = new Function
                    {
                        FUN_ID = Convert.ToInt32(reader["FUN_ID"]),
                        ROLE_ID = Convert.ToInt32(reader["ROLE_ID"]),
                        ROLE_NAME = reader["ROLE_NAME"].ToString(),
                        FUN_CODE = reader["FUN_CODE"].ToString(),
                        FUN_NAME = reader["FUN_NAME"].ToString(),
                        CREATED_BY = reader["CREATED_BY"].ToString(),
                        CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"]),
                        UPDATED_BY = reader["UPDATED_BY"]?.ToString(),
                        UPDATED_DATE = reader["UPDATED_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["UPDATED_DATE"]),
                        IS_ACTIVE = Convert.ToBoolean(reader["IS_ACTIVE"])
                    };
                }
            }

            return func != null ? Ok(func) : NotFound();
        }

        // ✅ Insert
        [HttpPost("insertFunction")]
        public IActionResult InsertFunction([FromBody] Function model)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("sp_Functions_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@ROLE_ID", model.ROLE_ID);
                cmd.Parameters.AddWithValue("@FUN_CODE", model.FUN_CODE);
                cmd.Parameters.AddWithValue("@FUN_NAME", model.FUN_NAME);
                cmd.Parameters.AddWithValue("@CREATED_BY", model.CREATED_BY);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", model.IS_ACTIVE);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Inserted Successfully", rows });
            }
        }

        // ✅ Update
        [HttpPut("updateFunctions/{id}")]
        public IActionResult UpdateFunction(int id, [FromBody] Function model)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("sp_Functions_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "UPDATE");
                cmd.Parameters.AddWithValue("@FUN_ID", id);
                cmd.Parameters.AddWithValue("@ROLE_ID", model.ROLE_ID);
                cmd.Parameters.AddWithValue("@FUN_CODE", model.FUN_CODE);
                cmd.Parameters.AddWithValue("@FUN_NAME", model.FUN_NAME);
                cmd.Parameters.AddWithValue("@UPDATED_BY", model.UPDATED_BY);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", model.IS_ACTIVE);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Updated Successfully", rows });
            }
        }

        // ✅ Delete
        [HttpDelete("deleteFunction/{id}")]
        public IActionResult DeleteFunction(int id)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            using (SqlCommand cmd = new SqlCommand("sp_Functions_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@FUN_ID", id);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Deleted Successfully", rows });
            }
        }

        [HttpGet("functions/{roleId}")]
        public ActionResult<List<FunctionDTO>> GetFunctionsByRole(int roleId)
        {
            var list = new List<FunctionDTO>();
            try
            {
                using var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                var cmd = new SqlCommand("sp_GetFunctionsByRole", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@RoleId", roleId);
                conn.Open();

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new FunctionDTO
                    {
                        FunId = Convert.ToInt32(reader["FUN_ID"]),
                        FunName = reader["FUN_NAME"].ToString(),
                        FunCode = reader["FUN_CODE"].ToString(),
                        RoleId = Convert.ToInt32(reader["ROLE_ID"])
                    });
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching functions: {ex.Message}");
            }
        }

    }
}
