namespace CodeMag_Project.Application.DTOs
{
    public class WorkOrderDetailsDto
    {
        public WorkOrderInfoDto WorkOrderInfo { get; set; } = null!;
        public ProductInfoDto ProductInfo { get; set; } = null!;
        public List<SerialNumberDto> SerialNumbers { get; set; }
    }

    public class WorkOrderInfoDto
    {
        public int WorkOrderId { get; set; }
        public string LotBatchNo { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; }
    }

    public class ProductInfoDto
    {
        public string ProductName { get; set; }
        public string GTIN { get; set; }
    }

    public class SerialNumberDto
    {
        public string SerialNumber { get; set; }
        public string FullGs1Code { get; set; }
        public string CaseSSCC { get; set; }
        public string PalletSSCC { get; set; }
    }

    public class WorkOrderDetailRawDto
    {
        public int WorkOrderId { get; set; }
        public string LotBatchNo { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; }
        public string ProductName { get; set; }
        public string GTIN { get; set; }
        public string SerialNumber { get; set; }
        public string FullGs1Code { get; set; }
        public string CaseSSCC { get; set; }
        public string PalletSSCC { get; set; }
    }
}
