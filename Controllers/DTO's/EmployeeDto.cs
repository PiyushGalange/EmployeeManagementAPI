
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementAPI.DTOs
{
    public class EmployeeDto
    {
        [Required]
        [MaxLength(100)]
        public string EmpName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int DepartmentID { get; set; }

        [Range(0, 10000000)]
        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
