using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag_Project.Application.Interfaces
{
    public interface ICameraService
    {
        Task<bool> CheckBarcodeAsync(string expectedBarcode);
    }
}
