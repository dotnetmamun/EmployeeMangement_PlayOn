namespace EmployeeMangement_PlayOn.Models
{
    public class AttendanceSummaryDto
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public int TotalPresent { get; set; }
        public int TotalAbsent { get; set; }
    }
}


