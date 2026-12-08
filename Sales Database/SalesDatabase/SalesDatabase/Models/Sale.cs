using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalesDatabase.Models
{
    internal class Sale
    {
        [Key]
        public int saleId { get; set; }
        public DateTime date { get; set; }
        public Product product { get; set; }
        public Customer customer { get; set; }
        public Store store { get; set; }
    }
}
