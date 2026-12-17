using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SpineWizard.Application.DTOs.Books
{
    public class CreateBookDto
    {
        [Required]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be 1 to 200 characters.")]

        public string Title { get; set; } = string.Empty;
        [Required]
        [StringLength(150, MinimumLength = 1, ErrorMessage = "Author must be 1 to 150 characters.")]
        public string Author { get; set; } = string.Empty;

        [Required]
        [StringLength(13, MinimumLength = 1, ErrorMessage = "ISBN must be 1 to 13 characters.")]
        public string ISBN { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(typeof(decimal), "0.01", "99999999.99",
    ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock must be a positive number")]
        public int StockQuantity { get; set; }

        [Required]
        public DateTime? PublishedDate { get; set; }
    }
}
