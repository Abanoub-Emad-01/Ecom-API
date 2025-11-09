using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.AddressDTOs
{
    public class AddressUpdateDTO 
    {
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? Governorate { get; set; }
        public string? Area { get; set; }
        public string? PostalCode { get; set; }
        public bool? IsDefault { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
