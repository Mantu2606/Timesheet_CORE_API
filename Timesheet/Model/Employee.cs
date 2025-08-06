namespace Timesheet.Model
{
    public class Employee
    {
        public int EmpId { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }

        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public long EmpMobileNo { get; set; }
        public string EmpEmailId { get; set; }
        public string? EmpPassword { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsActive { get; set; }

        public string? LineManagerName { get; set; }
        public int? LineManagerId { get; set; }
        public string? LineManagerEmailId { get; set; }
        public DateTime? EmpLastLogin { get; set; }
    }


}
