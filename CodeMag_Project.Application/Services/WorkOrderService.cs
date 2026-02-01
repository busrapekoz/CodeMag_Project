using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeMag_Project.Application.DTOs;
using CodeMag_Project.Application.Interfaces;
using CodeMag_Project.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace CodeMag_Project.Application.Services
{
    public class WorkOrderService
    {
        private readonly IWorkOrderRepository _repository;
        private readonly IGs1Service _gs1Service;
        private readonly IPrinterService _printer;
        private readonly ICameraService _camera;
        private readonly IPlcService _plc;
        private readonly ILogger<WorkOrderService> _logger;

        public WorkOrderService(
            IWorkOrderRepository repository, 
            IGs1Service gs1Service,
            IPrinterService printer,
            ICameraService camera,
            IPlcService plc,
            ILogger<WorkOrderService> logger)
        {
            _repository = repository;
            _gs1Service = gs1Service;
            _printer = printer;
            _camera = camera;
            _plc = plc;
            _logger = logger;
        }

        public async Task RunProductionSimulationAsync(int workOrderId)
        {
            _logger.LogInformation("Simülasyon başlatıldı - Work Order Id: {WorkOrderId}", workOrderId);

            var serials = await _repository.GetSerialNumbersByWorkOrderIdAsync(workOrderId);

            if (serials == null || !serials.Any())
            {
                _logger.LogWarning("Simülasyon başarısız - Work Order id: {WorkOrderId}", workOrderId);
                throw new Exception("Üretilecek seri numarası bulunamadı. Önce iş emrini oluşturulmalı.");
            }

            int counter = 0;
            int rejectCount = 0;

            foreach (var item in serials)
            {
                counter++;
                
                // Printer Simülasyonu
                await _printer.SendDataAsync(item.FullGs1Code);

                // Camera Simülasyonu
                bool isValid = await _camera.CheckBarcodeAsync(item.FullGs1Code);

                if (isValid)
                {
                    await _plc.SendProductionCountAsync(counter); // plc'deki güncel ürün sayısı
                }
                else
                {
                    rejectCount++;
                    _logger.LogWarning("Barkod doğrulama başarısız | Serial Number: {SerialNumber}", item.SerialNumber);
                    await _plc.SignalRejectAsync(); //plc hattı durdurma metodu
                }
            }

            _logger.LogInformation(
                "Simülasyon tamamlandı - Work Order Id: {WorkOrderId} | Toplam ürün sayısı: {Total} | Reddedilen ürün sayısı: {Rejected}", 
                workOrderId, counter, rejectCount);
        }

        public async Task ProcessWorkOrderAsync(WorkOrder workOrder, string gtin)
        {
            _logger.LogInformation(
                "İş emri iyapılıyor - Work Order Id: {WorkOrderId} | GTIN: {GTIN} | Adet: {Quantity}", 
                workOrder.Id, gtin, workOrder.TargetQuantity);

            var serials = new List<SerialNumberRegistry>();
            string palletSscc = _gs1Service.GenerateSscc(); // toplu iş emrinde tek palet SSCC
            string currentCaseSscc = _gs1Service.GenerateSscc(); // ilk koli
            int caseCount = 1; // Koli adedi

            for (int i = 0; i < workOrder.TargetQuantity; i++)
            {
                // Her 10 üründe bir koli SSCC yenilenir
                if (i > 0 && i % 10 == 0)
                {
                    currentCaseSscc = _gs1Service.GenerateSscc();
                    caseCount++;
                }

                string currentSn = (workOrder.SerialStartValue + i).ToString();
                string fullCode = _gs1Service.GenerateFullGs1Code(gtin, currentSn, workOrder.ExpiryDate, workOrder.LotBatchNo);

                serials.Add(new SerialNumberRegistry
                {
                    WorkOrderId = workOrder.Id,
                    SerialNumber = currentSn,
                    FullGs1Code = fullCode,
                    CaseSSCC = currentCaseSscc,
                    PalletSSCC = palletSscc
                });
            }

            await _repository.BulkInsertSerialNumbersAsync(serials);

            _logger.LogInformation(
                "İş emri tamamlandı | Work Order Id: {WorkOrderId} | Seri Sayısı: {SerialCount} | Koli Adedi: {CaseCount} | Palet Adedi: 1", 
                workOrder.Id, serials.Count, caseCount);
        }

        public async Task<WorkOrderDetailsDto?> GetWorkOrderDetailsAsync(int id)
        {
            var rawData = await _repository.GetWorkOrderDetailsAsync(id);

            if (rawData == null || !rawData.Any()) 
                return null;

            var firstRow = rawData.First();

            return new WorkOrderDetailsDto
            {
                WorkOrderInfo = new WorkOrderInfoDto
                {
                    WorkOrderId = firstRow.WorkOrderId,
                    LotBatchNo = firstRow.LotBatchNo,
                    ExpiryDate = firstRow.ExpiryDate,
                    Status = firstRow.Status
                },
                ProductInfo = new ProductInfoDto
                {
                    ProductName = firstRow.ProductName,
                    GTIN = firstRow.GTIN
                },
                SerialNumbers = rawData.Select(x => new SerialNumberDto
                {
                    SerialNumber = x.SerialNumber,
                    FullGs1Code = x.FullGs1Code,
                    CaseSSCC = x.CaseSSCC,
                    PalletSSCC = x.PalletSSCC
                }).ToList()
            };
        }
    }
}
