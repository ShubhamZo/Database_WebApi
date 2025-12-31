using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Models.DTOs
{
    public class ProductUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
