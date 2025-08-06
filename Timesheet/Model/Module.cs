namespace Timesheet.Model
{
    public class Module
    {
        public int MOD_ID { get; set; }
        public int FUN_ID { get; set; }
        public string MOD_CODE { get; set; }
        public string MOD_NAME { get; set; }
        public string? CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public bool IS_ACTIVE { get; set; }
        public string? FUN_NAME { get; set; }

    }
}
