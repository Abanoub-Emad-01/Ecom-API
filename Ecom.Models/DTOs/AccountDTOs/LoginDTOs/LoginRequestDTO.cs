using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Ecom.Models.DTOs.AccountDTOs.LoginDTOs
{
    public class LoginRequestDTO
    {
        [Required(ErrorMessage = "Username or Email is required.")]
        [StringLength(100, ErrorMessage = "Username or Email cannot exceed 100 characters.")]
        public string UserNameOrEmail { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 100 characters.")]
        public string Password { get; set; } = null!;
    }
}
