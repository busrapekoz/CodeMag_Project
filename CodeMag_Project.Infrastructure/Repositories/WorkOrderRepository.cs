using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeMag_Project.Application.DTOs;
using CodeMag_Project.Application.Interfaces;
using CodeMag_Project.Domain.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CodeMag_Project.Infrastructure.Repositories
{
    public class WorkOrderRepository : IWorkOrderRepository
    {
        private readonly string _connectionString;

        public WorkOrderRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task BulkInsertSerialNumbersAsync(IEnumerable<SerialNumberRegistry> serialNumbers)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"INSERT INTO SerialNumbers (WorkOrderId, SerialNumber, FullGs1Code, CaseSSCC, PalletSSCC) 
                        VALUES (@WorkOrderId, @SerialNumber, @FullGs1Code, @CaseSSCC, @PalletSSCC)";

            await connection.ExecuteAsync(sql, serialNumbers);
        }
     
        public async Task<IEnumerable<WorkOrderDetailRawDto>> GetWorkOrderDetailsAsync(int workOrderId)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
             SELECT 
                w.Id AS WorkOrderId, w.LotBatchNo, w.ExpiryDate, w.Status,
                p.Name AS ProductName, p.GTIN,
                s.SerialNumber, s.FullGs1Code, CaseSSCC, PalletSSCC
             FROM WorkOrders w
             INNER JOIN Products p ON w.ProductId = p.Id
             LEFT JOIN SerialNumbers s ON w.Id = s.WorkOrderId
                WHERE w.Id = @Id";

            return await connection.QueryAsync<WorkOrderDetailRawDto>(sql, new { Id = workOrderId });
        }

        public async Task<IEnumerable<SerialNumberRegistry>> GetSerialNumbersByWorkOrderIdAsync(int workOrderId)
        {
            using var connection = new SqlConnection(_connectionString);

            // İş emrine bağlı tüm seri numaralarını, kolileri ve paletleri getirir
            var sql = "SELECT * FROM SerialNumbers WHERE WorkOrderId = @workOrderId";

            return await connection.QueryAsync<SerialNumberRegistry>(sql, new { workOrderId });
        }
    }
}
