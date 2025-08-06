using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Model;

namespace Timesheet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModuleController : ControllerBase
    {
        private readonly string _connectionString;

        public ModuleController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }


        // ✅ Get All
        [HttpGet("getAllModules")]
        public IActionResult GetAllModules()
        {
            List<Module> list = new List<Module>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Modules_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GET");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Module
                    {
                        MOD_ID = Convert.ToInt32(reader["MOD_ID"]),
                        FUN_NAME = reader["FUN_NAME"].ToString(),
                        MOD_CODE = reader["MOD_CODE"].ToString(),
                        MOD_NAME = reader["MOD_NAME"].ToString(),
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
        [HttpGet("getModuleById/{id}")]
        public IActionResult GetModuleById(int id)
        {
            Module module = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Modules_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GETBYID");
                cmd.Parameters.AddWithValue("@MOD_ID", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    module = new Module
                    {
                        MOD_ID = Convert.ToInt32(reader["MOD_ID"]),
                        FUN_ID = Convert.ToInt32(reader["FUN_ID"]),
                        FUN_NAME = reader["FUN_NAME"].ToString(),
                        MOD_CODE = reader["MOD_CODE"].ToString(),
                        MOD_NAME = reader["MOD_NAME"].ToString(),
                        CREATED_BY = reader["CREATED_BY"].ToString(),
                        CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"]),
                        UPDATED_BY = reader["UPDATED_BY"]?.ToString(),
                        UPDATED_DATE = reader["UPDATED_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["UPDATED_DATE"]),
                        IS_ACTIVE = Convert.ToBoolean(reader["IS_ACTIVE"])
                    };
                }
            }

            return module != null ? Ok(module) : NotFound();
        }

        // ✅ Insert
        [HttpPost("insertModule")]
        public IActionResult InsertModule([FromBody] Module model)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Modules_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@FUN_ID", model.FUN_ID);
                cmd.Parameters.AddWithValue("@MOD_CODE", model.MOD_CODE);
                cmd.Parameters.AddWithValue("@MOD_NAME", model.MOD_NAME);
                cmd.Parameters.AddWithValue("@CREATED_BY", model.CREATED_BY);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", model.IS_ACTIVE);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Inserted Successfully", rows });
            }
        }

        // ✅ Update
        [HttpPut("updateModule/{id}")]
        public IActionResult UpdateModule(int id, [FromBody] Module model)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Modules_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "UPDATE");
                cmd.Parameters.AddWithValue("@MOD_ID", id);
                cmd.Parameters.AddWithValue("@FUN_ID", model.FUN_ID);
                cmd.Parameters.AddWithValue("@MOD_CODE", model.MOD_CODE);
                cmd.Parameters.AddWithValue("@MOD_NAME", model.MOD_NAME);
                cmd.Parameters.AddWithValue("@UPDATED_BY", model.UPDATED_BY);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", model.IS_ACTIVE);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Updated Successfully", rows });
            }
        }

        // ✅ Delete
        [HttpDelete("deleteModule/{id}")]
        public IActionResult DeleteModule(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Modules_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@MOD_ID", id);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Deleted Successfully", rows });
            }
        }

        // Get with MODULE BY FUNCTION ID
        [HttpGet("ByFunction/{funId}")]
        public IActionResult GetModulesByFunctionId(int funId)
        {
            List<Module> list = new List<Module>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_FunctionModule", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@funId", funId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Module
                    {
                        MOD_ID = Convert.ToInt32(reader["MOD_ID"]),
                        FUN_ID = Convert.ToInt32(reader["FUN_ID"]),
                        MOD_NAME = reader["MOD_NAME"].ToString(),

                        // Since these fields aren't returned by sp_FunctionModule,
                        // we leave them empty or with defaults:
                        MOD_CODE = null,
                        CREATED_BY = null,
                        CREATED_DATE = DateTime.MinValue,
                        UPDATED_BY = null,
                        UPDATED_DATE = null,
                        IS_ACTIVE = true
                    });
                }
            }

            return Ok(list);
        }

    }
}
