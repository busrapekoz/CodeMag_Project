using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeMag_Project.Application.Interfaces;

namespace CodeMag_Project.Infrastructure.Simulators
{
    public class PlcSimulator : IPlcService
    {
        public async Task SignalRejectAsync()
        {
            Console.WriteLine("[PLC] reddedildi, makine durduruldu.");
            await Task.CompletedTask;
        }

        public async Task SendProductionCountAsync(int count)
        {
            Console.WriteLine($"[PLC] Güncel sayı: {count}");
            await Task.CompletedTask;
        }
    }
}
