using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.AddressDTOs
{
    public class AddressCreateDTO
    {
        [Required(ErrorMessage = "UserId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "UserId must be a valid number.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "AddressLine1 is required.")]
        [StringLength(200, ErrorMessage = "AddressLine1 cannot exceed 200 characters.")]
        public string AddressLine1 { get; set; } = null!;

        [StringLength(200, ErrorMessage = "AddressLine2 cannot exceed 200 characters.")]
        public string? AddressLine2 { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Governorate is required.")]
        [StringLength(100, ErrorMessage = "Governorate cannot exceed 100 characters.")]
        public string Governorate { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Area cannot exceed 100 characters.")]
        public string? Area { get; set; }

        [StringLength(10, ErrorMessage = "PostalCode cannot exceed 10 characters.")]
        public string? PostalCode { get; set; }

        public bool IsDefault { get; set; } = false;
    }
}
