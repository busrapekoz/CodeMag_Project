using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag_Project.Application.Interfaces
{
    public interface IPrinterService
    {
        Task<bool> SendDataAsync(string barcode);
    }
}
