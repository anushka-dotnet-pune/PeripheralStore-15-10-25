using System;
using System.ComponentModel.DataAnnotations;

namespace PeripheralStore.Api.Models
{
    public class Peripheral
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Peripheral name is required")]
        public string Name { get; set; }

        [Required]
        public string Category { get; set; } // e.g., Keyboard, Mouse, Monitor

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")]
        public int QuantityInStock { get; set; }

        [Range(1, 100000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;
    }
}
