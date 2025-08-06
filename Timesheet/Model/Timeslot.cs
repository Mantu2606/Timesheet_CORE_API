namespace Timesheetproj.Model
{
    public class Timeslot
    {
        public int SLOT_ID { get; set; }
        public string TIMESLOT { get; set; }
        public string CREATED_BY { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string? UPDATED_BY { get; set; }
        public DateTime? UPDATED_DATE { get; set; }
        public bool IS_ACTIVE { get; set; }
    }
}
