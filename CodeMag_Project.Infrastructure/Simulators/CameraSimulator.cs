using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeMag_Project.Application.Interfaces;

namespace CodeMag_Project.Infrastructure.Simulators
{
    public class CameraSimulator : ICameraService
    {
        public async Task<bool> CheckBarcodeAsync(string expectedBarcode)
        {
            await Task.Delay(100); // Odaklanma süresi
            Console.WriteLine($"[CAMERA] Doğrulandı: OK");
            return true;
        }
    }
}
