using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeMag_Project.Application.Interfaces;

namespace CodeMag_Project.Application.Services
{
    public class Gs1Service : IGs1Service
    {
        public string GenerateFullGs1Code(string gtin, string serialNumber, string expiryDate, string lot)
        {
            // C(01)GTIN (21)SN (17)EXP (10)LOT
            return $"(01){gtin}(21){serialNumber}(17){expiryDate}(10){lot}";
        }
        public string GenerateSscc()
        {
            var random = new Random();
            string serial = "";
            for (int i = 0; i < 18; i++) serial += random.Next(0, 10).ToString();

            return $"(00){serial}";
        }
    }
}
