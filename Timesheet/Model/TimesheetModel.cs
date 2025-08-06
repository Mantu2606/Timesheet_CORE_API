namespace Timesheet.Model
{
    public class TimesheetModel
    {
        public int TIMESHEET_ID { get; set; }
        public DateTime TIMESHEET_DATE { get; set; }
        public int EMP_ID { get; set; }
        public int SLOT_ID { get; set; }
        public int HOURS { get; set; } // 1 = Full Hrs, 2 = Split Hrs
        public int PROJ_ID { get; set; }
        public int FUN_ID { get; set; }
        public int MOD_ID { get; set; }
        public string TIME_FROM { get; set; }
        public string TIME_TO { get; set; }
        public string TIMESHEET_DESC { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
    }

    public class TimesheetAdminViewModel
    {
        public DateTime TimesheetDate { get; set; }
        public string EmpName { get; set; } = string.Empty;
        public string TimeSlot { get; set; } = string.Empty;
        public int Hours { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string FunctionName { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string TimeFrom { get; set; } = string.Empty;
        public string TimeTo { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

}
