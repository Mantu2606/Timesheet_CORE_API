using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Model;

namespace Timesheet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {

        private readonly IConfiguration _configuration;

        public ClientController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("addClient")]
        public IActionResult AddClient([FromBody] Client client)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    string query = "sp_Client_CRUD";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Required action for INSERT logic in SP
                        cmd.Parameters.AddWithValue("@Action", "INSERT");

                        // Parameters needed for INSERT
                        cmd.Parameters.AddWithValue("@CLIENT_CODE", client.CLIENT_CODE);
                        cmd.Parameters.AddWithValue("@CLIENT_NAME", client.CLIENT_NAME);
                        cmd.Parameters.AddWithValue("@CREATED_BY", client.CREATED_BY ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IS_ACTIVE", client.IS_ACTIVE);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            return Ok(new { success = true, message = "Client added successfully" });
                        else
                            return BadRequest(new { success = false, message = "Failed to add client" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpGet("getAllClients")]
        public IActionResult GetAllClients()
        {
            List<Client> clients = new List<Client>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    string query = "sp_Client_CRUD";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "GET");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                clients.Add(new Client
                                {
                                    CLIENT_Id = Convert.ToInt32(reader["CLIENT_Id"]),
                                    CLIENT_CODE = reader["CLIENT_CODE"].ToString(),
                                    CLIENT_NAME = reader["CLIENT_NAME"].ToString(),
                                    CREATED_BY = reader["CREATED_BY"]?.ToString(),
                                    CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"]),
                                    UPDATED_BY = reader["UPDATED_BY"]?.ToString(),
                                    UPDATED_DATE = Convert.ToDateTime(reader["UPDATED_DATE"]),
                                    IS_ACTIVE = Convert.ToBoolean(reader["IS_ACTIVE"])
                                });
                            }
                        }
                    }
                }

                return Ok(clients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpGet("getClientById/{id}")]
        public IActionResult GetClientById(int id)
        {
            Client client = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    string query = "sp_Client_CRUD";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "GETBYID");
                        cmd.Parameters.AddWithValue("@CLIENT_Id", id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                client = new Client
                                {
                                    CLIENT_Id = Convert.ToInt32(reader["CLIENT_Id"]),
                                    CLIENT_CODE = reader["CLIENT_CODE"].ToString(),
                                    CLIENT_NAME = reader["CLIENT_NAME"].ToString(),
                                    CREATED_BY = reader["CREATED_BY"]?.ToString(),
                                    CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"]),
                                    UPDATED_BY = reader["UPDATED_BY"]?.ToString(),
                                    UPDATED_DATE = Convert.ToDateTime(reader["UPDATED_DATE"]),
                                    IS_ACTIVE = Convert.ToBoolean(reader["IS_ACTIVE"])
                                };
                            }
                        }
                    }
                }

                if (client == null)
                    return NotFound(new { success = false, message = "Client not found" });

                return Ok(client);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpPut("updateClient")]
        public IActionResult UpdateClient([FromBody] Client client)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    string query = "sp_Client_CRUD";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Action", "UPDATE");
                        cmd.Parameters.AddWithValue("@CLIENT_Id", client.CLIENT_Id);
                        cmd.Parameters.AddWithValue("@CLIENT_CODE", client.CLIENT_CODE);
                        cmd.Parameters.AddWithValue("@CLIENT_NAME", client.CLIENT_NAME);
                        cmd.Parameters.AddWithValue("@UPDATED_BY", client.UPDATED_BY ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@IS_ACTIVE", client.IS_ACTIVE);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            return Ok(new { success = true, message = "Client updated successfully" });
                        else
                            return NotFound(new { success = false, message = "Client not found or not updated" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpDelete("deleteClient/{id}")]
        public IActionResult DeleteClient(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    conn.Open();
                    string query = "sp_Client_CRUD";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Action", "DELETE");
                        cmd.Parameters.AddWithValue("@CLIENT_Id", id);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            return Ok(new { success = true, message = "Client deleted successfully" });
                        else
                            return NotFound(new { success = false, message = "Client not found" });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Error: " + ex.Message });
            }
        }

    }
}
