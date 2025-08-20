using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace WebBookApp.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        [Required]
        public string? Title { get; set; }
        public string? Genre { get; set; }
        [DataType(DataType.Currency)]
        public double? Price { get; set; }
        [Required]
        public string? Author { get; set; }
    }
}
