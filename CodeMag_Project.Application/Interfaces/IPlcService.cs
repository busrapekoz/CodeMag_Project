using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag_Project.Application.Interfaces
{
    //PLC - Hatalı üründe hattı durdurma ve red
    public interface IPlcService
    {
        Task SignalRejectAsync(); // Hatalı ürünü hattan atar
        Task SendProductionCountAsync(int count); // PLC'ye güncel sayıyı bildirir
    }
}
