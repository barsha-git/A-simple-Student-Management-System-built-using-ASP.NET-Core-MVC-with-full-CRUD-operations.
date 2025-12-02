using System.ComponentModel.DataAnnotations;
using System;
namespace StudentManagementSystem.Model
{
    public class Student
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string FullName { get; set; } = default!;
        [Required] 
        public string Email { get; set; } = default!;
        [Required, StringLength(200)]
        public string PhoneNumber { get; set; } = default!;
        [Required]
        [Display(Name = "Enrollment Nubmer")]
        public string EnrollmentNumber { get; set; } = default!;
        [Required]
        [Display(Name = "Address")]
        public string Address { get; set; } = default!;

        [DataType(DataType.Date)]
        [Display(Name ="Date of Birth")]
        public DateTime DateofBirth { get; set; }

        }
}
