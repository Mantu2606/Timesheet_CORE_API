using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Timesheetproj.Model;
using System.Text.Json;

namespace Timesheetproj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeslotController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly string _holidayFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Resources1", "holidays.json");

        public TimeslotController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }


        // ✅ Get All
        [HttpGet("getAllTimeslots")]
        public IActionResult GetAllTimeslots()
        {
            List<Timeslot> list = new List<Timeslot>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Timeslot_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GET");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Timeslot
                    {
                        SLOT_ID = Convert.ToInt32(reader["SLOT_ID"]),
                        TIMESLOT = reader["TIMESLOT"].ToString(),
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
        [HttpGet("getTimeslotsById/{id}")]
        public IActionResult GetTimeslotById(int id)
        {
            Timeslot slot = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Timeslot_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GETBYID");
                cmd.Parameters.AddWithValue("@SLOT_ID", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    slot = new Timeslot
                    {
                        SLOT_ID = Convert.ToInt32(reader["SLOT_ID"]),
                        TIMESLOT = reader["TIMESLOT"].ToString(),
                        CREATED_BY = reader["CREATED_BY"].ToString(),
                        CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"]),
                        UPDATED_BY = reader["UPDATED_BY"]?.ToString(),
                        UPDATED_DATE = reader["UPDATED_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["UPDATED_DATE"]),
                        IS_ACTIVE = Convert.ToBoolean(reader["IS_ACTIVE"])
                    };
                }
            }

            return slot != null ? Ok(slot) : NotFound();
        }

        // ✅ Insert
        [HttpPost("insertTimeslots")]
        public IActionResult InsertTimeslot([FromBody] Timeslot model)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Timeslot_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "INSERT");
                cmd.Parameters.AddWithValue("@TIMESLOT", model.TIMESLOT);
                cmd.Parameters.AddWithValue("@CREATED_BY", model.CREATED_BY);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", model.IS_ACTIVE);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Inserted Successfully", rows });
            }
        }

        // ✅ Update
        [HttpPut("updateTimeslot/{id}")]
        public IActionResult UpdateTimeslot(int id, [FromBody] Timeslot model)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Timeslot_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "UPDATE");
                cmd.Parameters.AddWithValue("@SLOT_ID", id);
                cmd.Parameters.AddWithValue("@TIMESLOT", model.TIMESLOT);
                cmd.Parameters.AddWithValue("@UPDATED_BY", model.UPDATED_BY);
                cmd.Parameters.AddWithValue("@IS_ACTIVE", model.IS_ACTIVE);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Updated Successfully", rows });
            }
        }

        // ✅ Delete
        [HttpDelete("deleteSlot/{id}")]
        public IActionResult DeleteTimeslot(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_Timeslot_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@SLOT_ID", id);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Deleted Successfully", rows });
            }
        }

        [HttpGet("get-holidays")]
        public IActionResult GetHolidays()
        {
            if (!System.IO.File.Exists(_holidayFilePath))
                return Ok(new List<DateTime>());

            var json = System.IO.File.ReadAllText(_holidayFilePath);
            var dates = JsonSerializer.Deserialize<List<DateTime>>(json);
            return Ok(dates);
        }

        [HttpPost("add-holiday")]
        public IActionResult AddHoliday([FromBody] HolidayModel model)
        {
            var dates = new List<DateTime>();
            if (System.IO.File.Exists(_holidayFilePath))
            {
                var json = System.IO.File.ReadAllText(_holidayFilePath);
                dates = JsonSerializer.Deserialize<List<DateTime>>(json);
            }

            if (!dates.Contains(model.Date.Date))
            {
                dates.Add(model.Date.Date);
                System.IO.File.WriteAllText(_holidayFilePath, JsonSerializer.Serialize(dates));
            }

            return Ok(new { message = "Holiday added successfully." });
        }

        [HttpPost("delete-holiday")]
        public IActionResult DeleteHoliday([FromBody] HolidayModel model)
        {
            if (!System.IO.File.Exists(_holidayFilePath))
                return NotFound();

            var json = System.IO.File.ReadAllText(_holidayFilePath);
            var dates = JsonSerializer.Deserialize<List<DateTime>>(json);
            dates.RemoveAll(d => d.Date == model.Date.Date);

            System.IO.File.WriteAllText(_holidayFilePath, JsonSerializer.Serialize(dates));
            return Ok(new { message = "Holiday removed." });
        }

    }
}
