using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag_Project.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string GTIN { get; set; } // (01) Barkod
        public Customer? Customer { get; set; }
    }
}
