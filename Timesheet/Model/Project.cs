namespace Timesheet.Model
{
    public class Project
    {
        public int ProjId { get; set; }              
        public int ClientId { get; set; }

        public string ClientName { get; set; }
        public string ProjCode { get; set; }         
        public string ProjName { get; set; }         
        public string? ProjDesc { get; set; }        
        public string? CreatedBy { get; set; }      
        public DateTime? CreatedDate { get; set; }   
        public string? UpdatedBy { get; set; }       
        public DateTime? UpdatedDate { get; set; }   
        public bool IsActive { get; set; }          
    }

    public class ProjectDTO
    {
        public int ProjId { get; set; }
        public string ProjCode { get; set; }
        public string ProjName { get; set; }
        public int ClientId { get; set; }
        public string ClientCode { get; set; }
        public string ClientName { get; set; }
    }

}
