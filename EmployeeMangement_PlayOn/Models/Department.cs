using System.ComponentModel.DataAnnotations;

namespace EmployeeMangement_PlayOn.Models
{
    public class Department
    {
        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Department name is required.")]
        [StringLength(100)]
        public string DepartmentName { get; set; }
    }
}
