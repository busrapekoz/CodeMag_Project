using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeMag_Project.Application.Interfaces;

namespace CodeMag_Project.Infrastructure.Simulators
{
    public class PrinterSimulator : IPrinterService
    {
        public async Task<bool> SendDataAsync(string barcode)
        {
            await Task.Delay(150); // Fiziksel baskı süresi
            Console.WriteLine($"[PRINTER] yazdırıldı: {barcode}");
            return true;
        }
    }
}
