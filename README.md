# GS1 L3 Serilizasyon ve Agregasyon Sistemi

GS1 standartlarına uygun L3 seviyesinde serilizasyon, agregasyon ve otomasyon entegrasyonu sağlayan bir backend sistemidir.

---

## Proje Özeti

Bu proje, üretim ortamlarında kullanılan GS1 standardına uygun seri numarası üretimi, koli/palet agregasyonu ve otomasyon cihazları (yazıcı, kamera, PLC) entegrasyonunu simüle eden bir sistemdir.

**Teknolojiler:**
- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core + Dapper
- MS SQL Server
- Windows Forms

---

### Katmanlı Mimari

| **Domain** | CodeMag_Project.Domain | Entity sınıfları |
| **Application** | CodeMag_Project.Application | Servisler, interface'ler |
| **Infrastructure** | CodeMag_Project.Infrastructure | Veritabanı(migration ve AppDbContext), repository'ler, simülatörler |
| **API** | CodeMag_Project.WebAPI | API controller'ları, exception middleware |
| **Client** | CodeMag_Project.Client | Windows Forms uygulaması |

---


### Gereksinimler
- .NET 8 SDK
- SQL Server
- Visual Studio 2022

### Adımlar

1. **Projeyi klonlayın:**
git clone https://github.com/[username]/CodeMag_Project.git
cd CodeMag_Project


2. **Veritabanı bağlantısını düzenleyin:**

"CodeMag_Project.WebAPI/appsettings.json" dosyasında connection string'i düzenleyin:
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=CodeMag_Project;Trusted_Connection=True;TrustServerCertificate=True"
  }
}

3. **Migration'ları uygulayın:**

cd CodeMag_Project.WebAPI
dotnet ef database update --project ../CodeMag_Project.Infrastructure


4. **Swagger'ı açın :**

https://localhost:5001/swagger

---

## API Endpoints

### Müşteri Yönetimi
| GET | /api/customers | Tüm müşterileri listele |
| POST | /api/customers | Yeni müşteri oluştur |

### Ürün Yönetimi
| POST | /api/products | Müşteriye bağlı ürün oluştur |

### İş Emri Yönetimi
| POST | /api/workorders | İş emri oluştur ve seri numaraları üret |
| GET | /api/workorders/{id}/details | İş emri detayları (zorunlu endpoint) |
| POST | /api/workorders/{id}/start-simulation | Üretim simülasyonunu başlat |

---

## GS1 Application Identifier'lar

| (01) | GTIN | Örnek: (01)08699999000015
| (21) | Seri Numarası | Örnek: (21)1000
| (17) | Son Kullanma Tarihi | Örnek: (17)261231
| (10) | Lot/Batch No | Örnek: (10)LOT001
| (00) | SSCC (Koli/Palet) | Örnek: (00)123456789012345678

### Örnek GS1 Çıktısı
(01)08699999000015(21)1000(17)261231(10)LOT001

---

## Agregasyon Yapısı

Sistem, ürün -> koli -> palet agregasyonunu destekler:
- Hangi ürünün hangi kolide, hangi kolinin hangi palette olduğu bilgisini verir.
- Her 10 üründe bir yeni koli SSCC üretilir
- Toplu iş emrindeki tüm koliler tek palet SSCC'ye bağlanır

---

## Entegrasyon Simülasyonu

Fiziksel cihazları simüle eden servisler:

| **PrinterSimulator** | IPrinterService | Barkod yazdırma simülasyonu |
| **CameraSimulator** | ICameraService | Barkod doğrulama simülasyonu |
| **PlcSimulator** | IPlcService | Doğruluğa göre red/hat durdurma|

---

## Veritabanı Şeması

CUSTOMER {
        int Id
        string Name
        string GLN
        string Description
    }

    PRODUCT {
        int Id
        int CustomerId
        string Name
        string GTIN
    }

    WORKORDER {
        int Id
        int ProductId
        string LotBatchNo
        datetime ExpiryDate
        int TargetQty
        string Status
    }

    SERIAL_NUMBER_REGISTRY {
        int Id
        int WorkOrderId
        string SerialNumber
        string FullGs1Code
        string CaseSSCC
        string PalletSSCC
    }

### Constraint'ler
- **Foreign Key:** Product -> Customer, WorkOrder -> Product
- **Unique:** GTIN (WorkOrderId + SerialNumber)
- **Index:** CaseSSCC, PalletSSCC

---

## Teknik Özellikler

### Clean Code & SOLID
- Dependency Injection
- Single Responsibility
- Repository Pattern

### Exception & Logging
- Global Exception Middleware
- ILogger<T>

### Performans
- Dapper ile toplu insert (BulkInsert)
- EF Core ile CRUD işlemleri
- Saniyede birden fazla doğrulama gerektirdiği için Dapper ORM kullanımı

---

## Örnek Kullanım Senaryosu

### 1. Müşteri Oluştur

POST /api/customers
{
  "name": "ABC İlaç A.Ş.",
  "gln": "0123456789123",
  "description": "İlaç üreticisi"
}

### 2. Ürün Oluştur

POST /api/products
{
  "customerId": 1,
  "name": "Aspirin 500mg",
  "gtin": "08699999000015"
}

### 3. İş Emri Oluştur

POST /api/workorders
{
  "productId": 1,
  "lotBatchNo": "LOT001",
  "expiryDate": "261231",
  "targetQuantity": 100,
  "serialStartValue": 1000
}


### 4. İş Emri Detaylarını Getir

GET /api/workorders/1/details

**Response:**

{
  "workOrderInfo": {
    "workOrderId": 1,
    "lotBatchNo": "LOT001",
    "expiryDate": "261231",
    "status": "Active"
  },
  "productInfo": {
    "productName": "Aspirin 500mg",
    "gtin": "08699999000015"
  },
  "serialNumbers": [
    {
      "serialNumber": "1000",
      "fullGs1Code": "(01)08699999000015(21)1000(17)261231(10)LOT001",
      "caseSSCC": "(00)123456789012345678",
      "palletSSCC": "(00)987654321098765432"
    }
  ]
}

## Bilgilendirme

**Windows Forms Client:** Arayüze değil mimari yapıya odaklanılması istendiği için sadece form eklendi, tasarlanmadı.

---

