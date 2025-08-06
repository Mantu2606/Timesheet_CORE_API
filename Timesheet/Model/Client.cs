using System.ComponentModel.DataAnnotations;

namespace Timesheet.Model
{
    public class Client
    {
        public int CLIENT_Id { get; set; }
        public string CLIENT_CODE { get; set; }
        public string ? CLIENT_NAME  { get; set; }
        public string? CREATED_BY { get; set; }
        public DateTime? CREATED_DATE { get; set; } = DateTime.UtcNow;
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; } = DateTime.UtcNow;
        public bool IS_ACTIVE { get; set; } = true;
    }
}
