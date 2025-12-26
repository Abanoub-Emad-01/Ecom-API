using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.AddressDTOs
{
    public class AddressUpdateDTO 
    {
        [StringLength(200, ErrorMessage = "AddressLine1 cannot exceed 200 characters.")]
        public string? AddressLine1 { get; set; }

        [StringLength(200, ErrorMessage = "AddressLine2 cannot exceed 200 characters.")]
        public string? AddressLine2 { get; set; }

        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        public string? City { get; set; }

        [StringLength(100, ErrorMessage = "Governorate cannot exceed 100 characters.")]
        public string? Governorate { get; set; }

        [StringLength(100, ErrorMessage = "Area cannot exceed 100 characters.")]
        public string? Area { get; set; }

        [StringLength(10, ErrorMessage = "PostalCode cannot exceed 10 characters.")]
        public string? PostalCode { get; set; }

        public bool? IsDefault { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
