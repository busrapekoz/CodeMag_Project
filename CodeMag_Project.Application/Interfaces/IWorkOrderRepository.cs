using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeMag_Project.Application.DTOs;
using CodeMag_Project.Domain.Entities;

namespace CodeMag_Project.Application.Interfaces
{
    public interface IWorkOrderRepository
    {
        Task BulkInsertSerialNumbersAsync(IEnumerable<SerialNumberRegistry> serialNumbers);
        Task<IEnumerable<WorkOrderDetailRawDto>> GetWorkOrderDetailsAsync(int workOrderId);
        Task<IEnumerable<SerialNumberRegistry>> GetSerialNumbersByWorkOrderIdAsync(int workOrderId);
    }
}
