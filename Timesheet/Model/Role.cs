namespace Timesheet.Model
{
    public class Role
    {
        public int RoleId { get; set; }                
        public string RoleCode { get; set; }            
        public string RoleName { get; set; }           
        public string? CreatedBy { get; set; }          
        public DateTime? CreatedDate { get; set; }    
        public string? UpdatedBy { get; set; }           
        public DateTime? UpdatedDate { get; set; }       
        public bool IsActive { get; set; }              
    }

}
