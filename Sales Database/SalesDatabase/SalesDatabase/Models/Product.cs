using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalesDatabase.Models
{
    internal class Product
    {
        [Key]
       public int productId { get; set; }
        [Required, MaxLength(50)]
        public string name { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }
        public ICollection<Sale> sales { get; set; }

    }
}
