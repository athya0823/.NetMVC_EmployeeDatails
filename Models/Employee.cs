using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeMVC.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required, Display(Name = "First Name"), StringLength(50)]
        public string FirstName { get; set; } = "";
        [Display(Name = "Middle Name"), StringLength(50)]
        public string MiddleName { get; set; } = "";
        [Required, Display(Name = "Last Name"), StringLength(50)]
        public string LastName { get; set; } = "";
        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }
        [Required, RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile must be 10 digits")]
        public string Mobile { get; set; } = "";
        [Required]
        public string Email { get; set; } = "";
        [Required]
        public string Country { get; set; } = "";
        [Required]
        public string State { get; set; } = "";
        [Required]
        public string City { get; set; } = "";
    }
}