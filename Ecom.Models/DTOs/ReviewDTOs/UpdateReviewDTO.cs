using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Models.DTOs.ReviewDTOs
{
    public class UpdateReviewDTO
    {
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int? Rating { get; set; }

        [StringLength(100, ErrorMessage = "Title can't exceed 100 characters")]
        public string? Title { get; set; }

        [StringLength(1000, ErrorMessage = "Comment can't exceed 1000 characters")]
        public string? Comment { get; set; }

        public bool? Approved { get; set; }
    }
}
