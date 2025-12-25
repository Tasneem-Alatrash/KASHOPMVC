using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace KASHOP.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "product name is required.")]
        [MinLength(3, ErrorMessage = "product name must be at least 3 characters.")]
        [MaxLength(100, ErrorMessage = "product name con't exceed 100 characters.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "product Description is required.")]
        [MinLength(20, ErrorMessage = "product Description must be at least 20 characters.")]
        public string Description { get; set; }
        [Required(ErrorMessage = "product Price is required.")]
        [Range(0.01, 10000, ErrorMessage = "product Price must be between 0.01 and 10000.")]
        public decimal Price { get; set; }
        [Range(1, 5)]
        public int? Rate { get; set; }
        [Required(ErrorMessage = "product Quantity is required.")]
        [Range(1,int.MaxValue)]
        public int Quantity { get; set; }
        [ValidateNever]
        public string? Image { get; set; }
        public int CategoryId { get; set; }
        [ValidateNever]
        public Category? Category { get; set; }
    }
}