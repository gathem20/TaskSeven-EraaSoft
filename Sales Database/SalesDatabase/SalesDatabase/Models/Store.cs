using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalesDatabase.Models
{
    internal class Store
    {
        [Key]
        public int storeId { get; set; }
        public string name { get; set; }
        public ICollection<Sale> sales { get; set; }
    }
}
