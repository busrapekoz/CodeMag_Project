using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CodeMag_Project.Domain.Entities
{
    public class SerialNumberRegistry
    {
        public long Id { get; set; }
        public int WorkOrderId { get; set; }
        public string SerialNumber { get; set; } // (21)
        public string FullGs1Code { get; set; } // Birleştirilmiş barkod
        
        // Ürün - Koli - Palet agregasyonu
        public string CaseSSCC { get; set; }   // Koli SSCC
        public string PalletSSCC { get; set; } // Palet SSCC

        public WorkOrder? WorkOrder { get; set; }
    }
}
