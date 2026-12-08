using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalesDatabase.Models
{
    internal class Customer
    {
        [Key]
        public int customerId { get; set; }
        [Required, MaxLength(100)]
        public string name { get; set; }
        public string email { get; set; }
        public string creditCardNumber { get; set; }
        public ICollection<Sale> sales { get; set; }
    }
}
