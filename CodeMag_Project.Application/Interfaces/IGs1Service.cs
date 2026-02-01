using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeMag_Project.Application.Interfaces
{
    public interface IGs1Service
    {
        string GenerateFullGs1Code(string gtin, string serialNumber, string expiryDate, string lot);
        string GenerateSscc();
    }
}
