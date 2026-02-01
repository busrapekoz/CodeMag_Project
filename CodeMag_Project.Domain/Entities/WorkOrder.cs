using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag_Project.Domain.Entities
{
    public class WorkOrder
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string LotBatchNo { get; set; } // (10)
        public string ExpiryDate { get; set; } // (17)
        public int TargetQuantity { get; set; }
        public int SerialStartValue { get; set; }
        public string Status { get; set; } // Bekliyor, Aktif, Bitti
        public Product? Product { get; set; }
    }
}
