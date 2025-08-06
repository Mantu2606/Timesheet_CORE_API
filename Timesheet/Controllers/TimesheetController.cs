using System.Data.SqlClient;
using System.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Timesheet.Model;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace Timesheet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimesheetController : ControllerBase
    {
        private readonly string _connectionString;

        public TimesheetController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }


        // ✅ Get All Timesheets
        [HttpGet]
        public IActionResult GetAllTimesheets()
        {
            List<TimesheetModel> list = new List<TimesheetModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DailyTimesheet_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GET");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new TimesheetModel
                    {
                        TIMESHEET_ID = Convert.ToInt32(reader["TIMESHEET_ID"]),
                        TIMESHEET_DATE = Convert.ToDateTime(reader["TIMESHEET_DATE"]),
                        EMP_ID = Convert.ToInt32(reader["EMP_ID"]),
                        SLOT_ID = Convert.ToInt32(reader["SLOT_ID"]),
                        HOURS = Convert.ToInt32(reader["HOURS"]),
                        PROJ_ID = Convert.ToInt32(reader["PROJ_ID"]),
                        FUN_ID = Convert.ToInt32(reader["FUN_ID"]),
                        MOD_ID = Convert.ToInt32(reader["MOD_ID"]),
                        TIME_FROM = reader["TIME_FROM"].ToString(),
                        TIME_TO = reader["TIME_TO"].ToString(),
                        TIMESHEET_DESC = reader["TIMESHEET_DESC"]?.ToString(),
                        CREATED_BY = reader["CREATED_BY"].ToString(),
                        CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"])
                    });
                }
            }

            return Ok(list);
        }

        // ✅ Get By ID
        [HttpGet("{id}")]
        public IActionResult GetTimesheetById(int id)
        {
            TimesheetModel model = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DailyTimesheet_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GETBYID");
                cmd.Parameters.AddWithValue("@TIMESHEET_ID", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    model = new TimesheetModel
                    {
                        TIMESHEET_ID = Convert.ToInt32(reader["TIMESHEET_ID"]),
                        TIMESHEET_DATE = Convert.ToDateTime(reader["TIMESHEET_DATE"]),
                        EMP_ID = Convert.ToInt32(reader["EMP_ID"]),
                        SLOT_ID = Convert.ToInt32(reader["SLOT_ID"]),
                        HOURS = Convert.ToInt32(reader["HOURS"]),
                        PROJ_ID = Convert.ToInt32(reader["PROJ_ID"]),
                        FUN_ID = Convert.ToInt32(reader["FUN_ID"]),
                        MOD_ID = Convert.ToInt32(reader["MOD_ID"]),
                        TIME_FROM = reader["TIME_FROM"].ToString(),
                        TIME_TO = reader["TIME_TO"].ToString(),
                        TIMESHEET_DESC = reader["TIMESHEET_DESC"]?.ToString(),
                        CREATED_BY = reader["CREATED_BY"].ToString(),
                        CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"])
                    };
                }
            }

            return model != null ? Ok(model) : NotFound();
        }

        // ✅ Insert Timesheet
        //[HttpPost("InsertTimesheet")]
        //public IActionResult InsertTimesheet([FromBody] TimesheetModel model)
        //{

        //    // ✅ Timesheet date validation window (10 AM today to 9:59 AM next day)
        //    DateTime now = DateTime.Now;
        //    DateTime windowStart = now.Hour < 10
        //        ? now.Date.AddDays(-1).AddHours(10)  // Before 10AM → yesterday 10AM
        //        : now.Date.AddHours(10);             // After 10AM → today 10AM

        //    DateTime windowEnd = windowStart.AddDays(1).AddMinutes(-1); // Till 9:59 AM next day

        //    if (model.TIMESHEET_DATE < windowStart || model.TIMESHEET_DATE > windowEnd)
        //    {
        //        return BadRequest($"TIMESHEET_DATE must be between {windowStart:yyyy-MM-dd hh:mm tt} and {windowEnd:yyyy-MM-dd hh:mm tt}.");
        //    }

        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(_connectionString))
        //        using (SqlCommand cmd = new SqlCommand("sp_DailyTimesheet_CRUD", conn))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@Action", "INSERT");
        //            cmd.Parameters.AddWithValue("@TIMESHEET_DATE", model.TIMESHEET_DATE);
        //            cmd.Parameters.AddWithValue("@EMP_ID", model.EMP_ID);
        //            cmd.Parameters.AddWithValue("@SLOT_ID", model.SLOT_ID);
        //            cmd.Parameters.AddWithValue("@HOURS", model.HOURS);
        //            cmd.Parameters.AddWithValue("@PROJ_ID", model.PROJ_ID);
        //            cmd.Parameters.AddWithValue("@FUN_ID", model.FUN_ID);
        //            cmd.Parameters.AddWithValue("@MOD_ID", model.MOD_ID);
        //            cmd.Parameters.AddWithValue("@TIME_FROM", model.TIME_FROM ?? (object)DBNull.Value);
        //            cmd.Parameters.AddWithValue("@TIME_TO", model.TIME_TO ?? (object)DBNull.Value);
        //            cmd.Parameters.AddWithValue("@TIMESHEET_DESC", model.TIMESHEET_DESC ?? "");
        //            cmd.Parameters.AddWithValue("@CREATED_BY", model.CREATED_BY);

        //            conn.Open();
        //            int rows = cmd.ExecuteNonQuery();

        //            return Ok(new { message = "Inserted Successfully", rows });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        [HttpPost("TimeSheetPost")]
        public IActionResult InsertTimesheet([FromBody] TimesheetModel model)
        {

            DateTime selectedDate = model.TIMESHEET_DATE.Date;

            // Load fixed holidays from JSON
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Resources1", "holidays.json");
            List<DateTime> holidayDates = new();

            if (System.IO.File.Exists(filePath))
            {
                var json = System.IO.File.ReadAllText(filePath);
                var holidays = JsonSerializer.Deserialize<List<string>>(json);
                holidayDates = holidays.Select(d => DateTime.Parse(d).Date).ToList();
            }


            // 1. Check if Sunday
            if (selectedDate.DayOfWeek == DayOfWeek.Sunday)
            {
                return BadRequest("Timesheet cannot be submitted on a Sunday (holiday).");
            }

            // 2. Check for 2nd and 4th Saturday
            if (selectedDate.DayOfWeek == DayOfWeek.Saturday)
            {
                int day = selectedDate.Day;
                int weekOfMonth = (day - 1) / 7 + 1;

                if (weekOfMonth == 2 || weekOfMonth == 4)
                {
                    return BadRequest("Timesheet cannot be submitted on 2nd or 4th Saturday (holiday).");
                }
            }

            // 3. Check if date exists in JSON holiday list
            if (holidayDates.Contains(selectedDate))
            {
                return BadRequest("Timesheet cannot be submitted on a public holiday.");
            }

            // Check if date is today, and current time is after 10 AM
            DateTime now = DateTime.Now;
            DateTime today = now.Date;
            bool isAfter10AM = now.Hour >= 10;

            // If selectedDate is today or after, allow submission
            if (selectedDate < today)
            {
                // Only block if submitting for a past date (before today) after 10AM
                if (isAfter10AM)
                {
                    return BadRequest("Cannot submit timesheet for previous date after 10AM.");
                }
            }

            // Continue with timesheet save...
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_DailyTimesheet_CRUD", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Action", "INSERT");
                        cmd.Parameters.AddWithValue("@TIMESHEET_DATE", selectedDate);
                        cmd.Parameters.AddWithValue("@EMP_ID", model.EMP_ID);
                        cmd.Parameters.AddWithValue("@SLOT_ID", model.SLOT_ID);
                        cmd.Parameters.AddWithValue("@HOURS", model.HOURS);
                        cmd.Parameters.AddWithValue("@PROJ_ID", model.PROJ_ID);
                        cmd.Parameters.AddWithValue("@FUN_ID", model.FUN_ID);
                        cmd.Parameters.AddWithValue("@MOD_ID", model.MOD_ID);
                        cmd.Parameters.AddWithValue("@TIME_FROM", model.TIME_FROM);
                        cmd.Parameters.AddWithValue("@TIME_TO", model.TIME_TO);
                        cmd.Parameters.AddWithValue("@TIMESHEET_DESC", model.TIMESHEET_DESC ?? "");
                        cmd.Parameters.AddWithValue("@CREATED_BY", model.CREATED_BY);

                        cmd.ExecuteNonQuery();
                    }
                }

                return Ok(new { message = "Inserted Successfully" });
            }
            catch (SqlException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        //[HttpGet("getAvailableSlotMinutes")]
        //public IActionResult GetAvailableSlotMinutes(int empId, int slotId, DateTime date)
        //{
        //    var result = new
        //    {
        //        AvailableMinutes = 0,
        //        UsedMinutes = 0,
        //        TotalMinutes = 0,
        //        StatusMessage = ""
        //    };

        //    using (SqlConnection conn = new SqlConnection(_connectionString))
        //    using (SqlCommand cmd = new SqlCommand("sp_GetAvailableSlotMinutes", conn))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@EMP_ID", empId);
        //        cmd.Parameters.AddWithValue("@SLOT_ID", slotId);
        //        cmd.Parameters.AddWithValue("@TIMESHEET_DATE", date.Date); // Ensure we only use the date part

        //        conn.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();

        //        if (reader.Read())
        //        {
        //            result = new
        //            {
        //                AvailableMinutes = reader.GetInt32(0),
        //                UsedMinutes = reader.GetInt32(1),
        //                TotalMinutes = reader.GetInt32(2),
        //                StatusMessage = reader.GetString(3)
        //            };
        //        }
        //    }

        //    return Ok(result);
        //}
        //[HttpGet("getAvailableSlots")]
        //public IActionResult GetAvailableSlots(int empId, DateTime date, int interval)
        //{
        //    var result = new List<object>();
        //    using (SqlConnection conn = new SqlConnection(_connectionString))
        //    using (SqlCommand cmd = new SqlCommand("sp_GenerateAvailableSlots", conn))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@EMP_ID", empId);
        //        cmd.Parameters.AddWithValue("@DATE", date);
        //        cmd.Parameters.AddWithValue("@SLOT_INTERVAL_MIN", interval);

        //        conn.Open();
        //        SqlDataReader reader = cmd.ExecuteReader();
        //        while (reader.Read())
        //        {
        //            result.Add(new
        //            {
        //                slotId = reader.GetInt32(0),
        //                timeFrom = reader.GetTimeSpan(1).ToString(@"hh\:mm"),
        //                timeTo = reader.GetTimeSpan(2).ToString(@"hh\:mm")
        //            });
        //        }
        //    }

        //    return Ok(result);
        //}

        // ✅ Update Timesheet
        [HttpPut("{id}")]
        public IActionResult UpdateTimesheet(int id, [FromBody] TimesheetModel model)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DailyTimesheet_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "UPDATE");
                cmd.Parameters.AddWithValue("@TIMESHEET_ID", id);
                cmd.Parameters.AddWithValue("@TIMESHEET_DATE", model.TIMESHEET_DATE);
                cmd.Parameters.AddWithValue("@EMP_ID", model.EMP_ID);
                cmd.Parameters.AddWithValue("@SLOT_ID", model.SLOT_ID);
                cmd.Parameters.AddWithValue("@HOURS", model.HOURS);
                cmd.Parameters.AddWithValue("@PROJ_ID", model.PROJ_ID);
                cmd.Parameters.AddWithValue("@FUN_ID", model.FUN_ID);
                cmd.Parameters.AddWithValue("@MOD_ID", model.MOD_ID);
                cmd.Parameters.AddWithValue("@TIME_FROM", model.TIME_FROM);
                cmd.Parameters.AddWithValue("@TIME_TO", model.TIME_TO);
                cmd.Parameters.AddWithValue("@TIMESHEET_DESC", model.TIMESHEET_DESC ?? "");

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Updated Successfully", rows });
            }
        }

        [HttpGet("byEmployee/{empId}")]
        public IActionResult GetTimesheetsByEmployee(int empId)
        {
            List<TimesheetModel> list = new List<TimesheetModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DailyTimesheet_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GETBYEMP");
                cmd.Parameters.AddWithValue("@EMP_ID", empId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new TimesheetModel
                    {
                        TIMESHEET_ID = Convert.ToInt32(reader["TIMESHEET_ID"]),
                        TIMESHEET_DATE = Convert.ToDateTime(reader["TIMESHEET_DATE"]),
                        EMP_ID = Convert.ToInt32(reader["EMP_ID"]),
                        SLOT_ID = Convert.ToInt32(reader["SLOT_ID"]),
                        HOURS = Convert.ToInt32(reader["HOURS"]),
                        PROJ_ID = Convert.ToInt32(reader["PROJ_ID"]),
                        FUN_ID = Convert.ToInt32(reader["FUN_ID"]),
                        MOD_ID = Convert.ToInt32(reader["MOD_ID"]),
                        TIME_FROM = reader["TIME_FROM"].ToString(),
                        TIME_TO = reader["TIME_TO"].ToString(),
                        TIMESHEET_DESC = reader["TIMESHEET_DESC"]?.ToString(),
                        CREATED_BY = reader["CREATED_BY"].ToString(),
                        CREATED_DATE = Convert.ToDateTime(reader["CREATED_DATE"])
                    });
                }
            }

            return Ok(list);
        }

        // ✅ Delete Timesheet
        [HttpDelete("{id}")]
        public IActionResult DeleteTimesheet(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DailyTimesheet_CRUD", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "DELETE");
                cmd.Parameters.AddWithValue("@TIMESHEET_ID", id);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return Ok(new { message = "Deleted Successfully", rows });
            }
        }

        [HttpGet("getAllTimesheetsAdmin")]
        public IActionResult GetAllTimesheetsAdmin(int page = 1, int pageSize = 10)
        {
            var list = new List<TimesheetAdminViewModel>();
            int totalCount = 0;

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("getTimesheetAdmin", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageNumber", page);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    // First result: total count
                    if (reader.Read())
                    {
                        totalCount = Convert.ToInt32(reader["TotalCount"]);
                    }

                    // Move to next result set (actual data)
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            list.Add(new TimesheetAdminViewModel
                            {
                                TimesheetDate = reader.GetDateTime(reader.GetOrdinal("TIMESHEET_DATE")),
                                EmpName = reader["EMP_NAME"].ToString(),
                                TimeSlot = reader["TIMESLOT"].ToString(),
                                Hours = Convert.ToInt32(reader["HOURS"]),
                                ProjectName = reader["PROJ_NAME"].ToString(),
                                FunctionName = reader["FUN_NAME"].ToString(),
                                ModuleName = reader["MOD_NAME"].ToString(),
                                TimeFrom = reader["TIME_FROM"].ToString(),
                                TimeTo = reader["TIME_TO"].ToString(),
                                Description = reader["TIMESHEET_DESC"]?.ToString(),
                                CreatedBy = reader["CREATED_BY"].ToString(),
                                CreatedDate = Convert.ToDateTime(reader["CREATED_DATE"])
                            });
                        }
                    }
                }
            }

            return Ok(new { totalCount, data = list });
        }


        [HttpGet("getUserAllTimesheets")]
        public IActionResult GetUserTimesheets(int empId, int page = 1, int pageSize = 10)
        {
            var list = new List<TimesheetAdminViewModel>();
            int totalCount = 0;

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("getTimesheetByEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EMP_ID", empId);
                cmd.Parameters.AddWithValue("@PageNumber", page);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    // First result: total count
                    if (reader.Read())
                    {
                        totalCount = Convert.ToInt32(reader["TotalCount"]);
                    }

                    // Move to next result set (actual timesheet data)
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            list.Add(new TimesheetAdminViewModel
                            {
                                TimesheetDate = reader.GetDateTime(reader.GetOrdinal("TIMESHEET_DATE")),
                                EmpName = reader["EMP_NAME"].ToString(),
                                TimeSlot = reader["TIMESLOT"].ToString(),
                                Hours = Convert.ToInt32(reader["HOURS"]),
                                ProjectName = reader["PROJ_NAME"].ToString(),
                                FunctionName = reader["FUN_NAME"].ToString(),
                                ModuleName = reader["MOD_NAME"].ToString(),
                                TimeFrom = reader["TIME_FROM"].ToString(),
                                TimeTo = reader["TIME_TO"].ToString(),
                                Description = reader["TIMESHEET_DESC"]?.ToString(),
                                CreatedBy = reader["CREATED_BY"].ToString(),
                                CreatedDate = Convert.ToDateTime(reader["CREATED_DATE"])
                            });
                        }
                    }
                }
            }

            return Ok(new { totalCount, data = list });
        }

        [HttpGet("GetTodaysTimesheet")]
        public IActionResult GetTodaysTimesheet(int empId, int pageNumber = 1, int pageSize = 10)
        {
            var timesheetList = new List<object>();
            int totalCount = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("getTodaysTimesheetByEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EMP_ID", empId);
                cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read total count (first result set)
                    if (reader.Read())
                    {
                        totalCount = Convert.ToInt32(reader["TotalCount"]);
                    }

                    // Move to second result set
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            timesheetList.Add(new
                            {
                                TimesheetDate = Convert.ToDateTime(reader["TIMESHEET_DATE"]).ToString("yyyy-MM-dd"),
                                EmployeeName = reader["EMP_NAME"].ToString(),
                                Timeslot = reader["TIMESLOT"].ToString(),
                                Hours = Convert.ToInt32(reader["HOURS"]),
                                ProjectName = reader["PROJ_NAME"].ToString(),
                                FunctionName = reader["FUN_NAME"].ToString(),
                                ModuleName = reader["MOD_NAME"].ToString(),
                                TimeFrom = reader["TIME_FROM"].ToString(),
                                TimeTo = reader["TIME_TO"].ToString(),
                                Description = reader["TIMESHEET_DESC"].ToString(),
                                CreatedBy = reader["CREATED_BY"].ToString(),
                                CreatedDate = Convert.ToDateTime(reader["CREATED_DATE"]).ToString("yyyy-MM-dd HH:mm")
                            });
                        }
                    }
                }
            }

            return Ok(new
            {
                TotalCount = totalCount,
                Timesheets = timesheetList
            });
        }

    }
}
