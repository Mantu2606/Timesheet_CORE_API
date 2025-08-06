using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Model;

namespace Timesheet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ProjectController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("addProject")]
        public IActionResult AddProject([FromBody] Project project)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_Project_CRUD", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "INSERT");
                        cmd.Parameters.AddWithValue("@CLIENT_ID", project.ClientId);
                        cmd.Parameters.AddWithValue("@PROJ_CODE", project.ProjCode);
                        cmd.Parameters.AddWithValue("@PROJ_NAME", project.ProjName);
                        cmd.Parameters.AddWithValue("@PROJ_DESC", project.ProjDesc ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@CREATED_BY", project.CreatedBy ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IS_ACTIVE", project.IsActive);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0
                            ? Ok(new { success = true, message = "Project added successfully" })
                            : BadRequest(new { success = false, message = "Failed to add project" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpGet("getAllProjects")]
        public IActionResult GetAllProjects()
        {
            List<Project> projects = new List<Project>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_Project_CRUD", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "GET");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                projects.Add(new Project
                                {
                                    ProjId = Convert.ToInt32(reader["PROJ_ID"]),
                                    ClientId = Convert.ToInt32(reader["CLIENT_ID"]),
                                    ClientName = reader["CLIENT_NAME"].ToString(),
                                    ProjCode = reader["PROJ_CODE"].ToString(),
                                    ProjName = reader["PROJ_NAME"].ToString(),
                                    ProjDesc = reader["PROJ_DESC"]?.ToString(),
                                    CreatedBy = reader["CREATED_BY"]?.ToString(),
                                    CreatedDate = reader["CREATED_DATE"] as DateTime?,
                                    UpdatedBy = reader["UPDATED_BY"]?.ToString(),
                                    UpdatedDate = reader["UPDATED_DATE"] as DateTime?,
                                    IsActive = Convert.ToBoolean(reader["IS_ACTIVE"])
                                });
                            }
                        }
                    }
                }

                return Ok(projects);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpGet("getProjectById/{id}")]
        public IActionResult GetProjectById(int id)
        {
            Project project = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_Project_CRUD", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "GETBYID");
                        cmd.Parameters.AddWithValue("@PROJ_ID", id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                project = new Project
                                {
                                    ProjId = Convert.ToInt32(reader["PROJ_ID"]),
                                    ClientId = Convert.ToInt32(reader["CLIENT_ID"]),
                                    ProjCode = reader["PROJ_CODE"].ToString(),
                                    ProjName = reader["PROJ_NAME"].ToString(),
                                    ProjDesc = reader["PROJ_DESC"]?.ToString(),
                                    CreatedBy = reader["CREATED_BY"]?.ToString(),
                                    CreatedDate = reader["CREATED_DATE"] as DateTime?,
                                    UpdatedBy = reader["UPDATED_BY"]?.ToString(),
                                    UpdatedDate = reader["UPDATED_DATE"] as DateTime?,
                                    IsActive = Convert.ToBoolean(reader["IS_ACTIVE"])
                                };
                            }
                        }
                    }
                }

                if (project == null)
                    return NotFound(new { success = false, message = "Project not found" });

                return Ok(project);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPut("updateProject")]
        public IActionResult UpdateProject([FromBody] Project project)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_Project_CRUD", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "UPDATE");
                        cmd.Parameters.AddWithValue("@PROJ_ID", project.ProjId);
                        cmd.Parameters.AddWithValue("@CLIENT_ID", project.ClientId);
                        cmd.Parameters.AddWithValue("@PROJ_CODE", project.ProjCode);
                        cmd.Parameters.AddWithValue("@PROJ_NAME", project.ProjName);
                        cmd.Parameters.AddWithValue("@PROJ_DESC", project.ProjDesc ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@UPDATED_BY", project.UpdatedBy ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IS_ACTIVE", project.IsActive);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0
                            ? Ok(new { success = true, message = "Project updated successfully" })
                            : NotFound(new { success = false, message = "Project not found or not updated" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpDelete("deleteProject/{id}")]
        public IActionResult DeleteProject(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_Project_CRUD", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "DELETE");
                        cmd.Parameters.AddWithValue("@PROJ_ID", id);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0
                            ? Ok(new { success = true, message = "Project deleted successfully" })
                            : NotFound(new { success = false, message = "Project not found" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpGet("client-projects")]
        public ActionResult<List<ProjectDTO>> GetAllProjectswithClientCode()
        {
            var projects = new List<ProjectDTO>();
            try
            {
                using var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                var cmd = new SqlCommand("sp_GetAllProjectsWithClient",conn);

                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    projects.Add(new ProjectDTO
                    {
                        ProjId = Convert.ToInt32(reader["PROJ_ID"]),
                        ProjCode = reader["PROJ_CODE"].ToString(),
                        ProjName = reader["PROJ_NAME"].ToString(),
                        ClientId = Convert.ToInt32(reader["CLIENT_ID"]),
                        ClientCode = reader["CLIENT_CODE"].ToString(),
                        ClientName = reader["CLIENT_NAME"].ToString()
                    });
                }

                return Ok(projects);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching projects: {ex.Message}");
            }
        }

    }

}
