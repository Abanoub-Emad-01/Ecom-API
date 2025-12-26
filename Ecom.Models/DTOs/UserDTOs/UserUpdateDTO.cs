using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.UserDTOs
{
    public class UserUpdateDTO
    {
        [StringLength(100, ErrorMessage = "FullName can't exceed 100 characters")]
        public string? FullName { get; set; }

        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string? PhoneNumber { get; set; }

        public bool? IsActive { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string? Email { get; set; } = null!;
    }
}
