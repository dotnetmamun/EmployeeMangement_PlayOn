namespace EmployeeMangement_PlayOn.Models
{
    public class EmployeeDto
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public string DepartmentName { get; set; }   // Joined from Department table
        public DateTime JoinDate { get; set; }
        public decimal Salary { get; set; }
    }
}
