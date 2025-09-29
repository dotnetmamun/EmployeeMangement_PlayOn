using System.ComponentModel.DataAnnotations;

namespace EmployeeMangement_PlayOn.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        public int DepartmentID { get; set; }

        public DateTime JoinDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Salary must be greater than 0.")]
        public decimal Salary { get; set; }
    }
}
