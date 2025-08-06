namespace Timesheet.Model
{
    public class Function
    {
        public int FUN_ID { get; set; }
        public int ROLE_ID { get; set; }
        public string? ROLE_NAME { get; set; }
        public string FUN_CODE { get; set; }
        public string? FUN_NAME { get; set; }
        public string? CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public bool IS_ACTIVE { get; set; }
    }

    public class FunctionDTO
    {
        public int FunId { get; set; }
        public string FunCode { get; set; } = string.Empty;
        public string FunName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
    }

}
