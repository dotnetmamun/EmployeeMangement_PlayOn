using System.ComponentModel.DataAnnotations;

namespace EmployeeMangement_PlayOn.Models
{
    public class AttendanceInsertDto
    {
        public int EmployeeID { get; set; }

        public DateTime AttendanceDate { get; set; }

        [RegularExpression("Present|Absent", ErrorMessage = "Status must be either 'Present' or 'Absent'.")]
        public string Status { get; set; }
    }
}
