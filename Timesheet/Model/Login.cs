using Timesheet.Model;

namespace Timesheetproj.Model
{
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class LoginResponse
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }     // For response
        public string EmpEmailId { get; set; }  // For response
        public long EmpMobileNo { get; set; }   // For response
        public int RoleId { get; set; }         // For response
        public string RoleName { get; set; }    // For response
        public List<Function> functions { get; set; } // For response
    }
}
