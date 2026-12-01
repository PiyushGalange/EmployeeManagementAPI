
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementAPI.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeID { get; set; }

        [Required]
        [MaxLength(100)]
        public string EmpName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        public int DepartmentID { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 10000000)]
        public decimal Salary { get; set; }

        [Column(TypeName = "date")]
        public DateTime JoiningDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
