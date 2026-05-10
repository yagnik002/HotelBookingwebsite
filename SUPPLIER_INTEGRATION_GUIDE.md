# Hotel Booking API: Supplier Integration & Commission Guide

## 1. Free Hotel Suppliers (No Upfront Cost)

| Supplier | Features | Pricing Model |
|----------|----------|---------------|
| **Agoda** | Hotels, rates, availability, rewards | Free signup, 3-25% commission |
| **Booking.com** | Hotel data, availability, rates, reviews | Affiliate program, commission-based |
| **Expedia** | Hotels, flights, activities, packages | Performance-based, 5-20% |
| **Amadeus** | Hotels, flights, NDC data | Free test environment |
| **HotelBeds** | Hotels, bed banks, dynamic content | Wholesale rates (B2B) |
| **RapidAPI** | Multiple supplier APIs in one | Free tier + paid plans |

**Recommendation for beginners:** Start with **Agoda** - easiest to integrate and no upfront cost.

---

## 2. Commission Calculation

### Basic Formula
```
Commission = Room Price × (Commission Percentage / 100)
```

### Example
- Room Price: **$500**
- Commission Rate: **15%**
- Your Earnings: **$500 × 0.15 = $75**

### Tiered Commission Model
Increase earnings based on booking volume:
- **0-99 bookings:** 10%
- **100-499 bookings:** 12%
- **500-999 bookings:** 15%
- **1000+ bookings:** 20%

---

## 3. Required Database Schema Changes

### Create Supplier Table

```sql
CREATE TABLE Suppliers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255),              -- "Booking.com", "Agoda"
    ApiKey NVARCHAR(MAX),             -- Encrypted API key
    ApiEndpoint NVARCHAR(500),        -- https://api.booking.com/...
    CommissionPercent DECIMAL(5,2),   -- 15.5 for 15.5%
    IsActive BIT,                     -- 1 = active, 0 = inactive
    CreatedAt DATETIME DEFAULT GETUTCDATE()
);
```

### Update Hotel Entity

Add these columns to the Hotels table:
```sql
ALTER TABLE Hotels ADD
    SupplierId INT FOREIGN KEY REFERENCES Suppliers(Id),
    ExternalHotelId NVARCHAR(255),    -- Supplier's hotel ID
    ExternalUrl NVARCHAR(500);        -- Link to supplier's page
```

### Update Booking Entity

Add commission tracking:
```sql
ALTER TABLE Bookings ADD
    Commission DECIMAL(10,2),         -- Calculated earnings
    SupplierId INT FOREIGN KEY REFERENCES Suppliers(Id);
```

---

## 4. C# Implementation

### Supplier Entity Model

```csharp
namespace HotelBookingAPI.Modules.Supplier.Models;

public class SupplierEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;           // "Booking.com"
    public string ApiKey { get; set; } = string.Empty;         // Encrypted
    public string ApiEndpoint { get; set; } = string.Empty;    // API URL
    public decimal CommissionPercent { get; set; }             // 15.5
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public ICollection<HotelEntity> Hotels { get; set; } = new List<HotelEntity>();
}
```

### Update Hotel Entity

```csharp
// Add to HotelEntity
public int SupplierId { get; set; }
public string ExternalHotelId { get; set; } = string.Empty;
public string ExternalUrl { get; set; } = string.Empty;

// Navigation
public SupplierEntity Supplier { get; set; }
```

### Update Booking Entity

```csharp
// Add to BookingEntity
public decimal Commission { get; set; }  // Calculated commission
public int SupplierId { get; set; }      // Which supplier

// Navigation
public SupplierEntity Supplier { get; set; }
```

### Commission Service

```csharp
namespace HotelBookingAPI.Modules.Supplier.Services;

public interface ICommissionService
{
    decimal CalculateCommission(decimal roomPrice, decimal commissionPercent);
    decimal GetTieredCommissionRate(int totalBookings);
    decimal CalculateTieredCommission(decimal roomPrice, int totalBookings);
}

public class CommissionService : ICommissionService
{
    /// <summary>
    /// Calculate basic commission
    /// </summary>
    public decimal CalculateCommission(decimal roomPrice, decimal commissionPercent)
    {
        return roomPrice * (commissionPercent / 100);
    }

    /// <summary>
    /// Get tiered rate based on booking volume
    /// </summary>
    public decimal GetTieredCommissionRate(int totalBookings)
    {
        return totalBookings switch
        {
            < 100 => 10m,      // 10%
            < 500 => 12m,      // 12%
            < 1000 => 15m,     // 15%
            _ => 20m           // 20%
        };
    }

    /// <summary>
    /// Calculate commission using tiered rates
    /// </summary>
    public decimal CalculateTieredCommission(decimal roomPrice, int totalBookings)
    {
        var rate = GetTieredCommissionRate(totalBookings);
        return CalculateCommission(roomPrice, rate);
    }
}
```

### Supplier Repository

```csharp
namespace HotelBookingAPI.Modules.Supplier.Data.Repositories;

public interface ISupplierRepository
{
    Task<SupplierEntity> GetById(int id);
    Task<IEnumerable<SupplierEntity>> GetAll();
    Task<IEnumerable<SupplierEntity>> GetActiveSuppliers();
    Task Add(SupplierEntity supplier);
    Task Update(SupplierEntity supplier);
}

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _context;

    public SupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SupplierEntity> GetById(int id)
    {
        return await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<SupplierEntity>> GetAll()
    {
        return await _context.Suppliers.ToListAsync();
    }

    public async Task<IEnumerable<SupplierEntity>> GetActiveSuppliers()
    {
        return await _context.Suppliers
            .Where(s => s.IsActive)
            .ToListAsync();
    }

    public async Task Add(SupplierEntity supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();
    }

    public async Task Update(SupplierEntity supplier)
    {
        _context.Suppliers.Update(supplier);
        await _context.SaveChangesAsync();
    }
}
```

### Supplier Service

```csharp
namespace HotelBookingAPI.Modules.Supplier.Services;

public interface ISupplierService
{
    Task<SupplierEntity> GetSupplierById(int id);
    Task<List<SupplierDto>> GetAllSuppliers();
    Task CreateSupplier(SupplierCreateDto dto);
}

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repository;
    private readonly IMapper _mapper;

    public SupplierService(ISupplierRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SupplierEntity> GetSupplierById(int id)
    {
        return await _repository.GetById(id);
    }

    public async Task<List<SupplierDto>> GetAllSuppliers()
    {
        var suppliers = await _repository.GetAll();
        return _mapper.Map<List<SupplierDto>>(suppliers);
    }

    public async Task CreateSupplier(SupplierCreateDto dto)
    {
        var supplier = _mapper.Map<SupplierEntity>(dto);
        await _repository.Add(supplier);
    }
}
```

### Update Booking Service with Commission Calculation

```csharp
public class BookingService
{
    private readonly IBookingRepository _bookingRepo;
    private readonly IHotelRepository _hotelRepo;
    private readonly ISupplierRepository _supplierRepo;
    private readonly ICommissionService _commissionService;
    private readonly IMapper _mapper;

    public async Task<BookingDto> CreateBooking(BookingCreateDto dto)
    {
        // Get hotel and supplier
        var hotel = await _hotelRepo.GetById(dto.HotelId);
        var supplier = await _supplierRepo.GetById(hotel.SupplierId);

        // Calculate commission
        decimal commission = _commissionService.CalculateCommission(
            dto.TotalPrice,
            supplier.CommissionPercent
        );

        // Create booking with commission
        var booking = new BookingEntity
        {
            HotelId = dto.HotelId,
            UserId = dto.UserId,
            CheckInDate = dto.CheckInDate,
            CheckOutDate = dto.CheckOutDate,
            TotalPrice = dto.TotalPrice,
            Commission = commission,
            SupplierId = hotel.SupplierId,
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTime.UtcNow
        };

        await _bookingRepo.Add(booking);
        return _mapper.Map<BookingDto>(booking);
    }
}
```

---

## 5. Integration Steps

### Step 1: Create Migration
```bash
dotnet ef migrations add AddSupplierIntegration
dotnet ef database update
```

### Step 2: Register Services in Program.cs
```csharp
// Add to dependency injection
services.AddScoped<ISupplierRepository, SupplierRepository>();
services.AddScoped<ISupplierService, SupplierService>();
services.AddScoped<ICommissionService, CommissionService>();
```

### Step 3: Create Supplier API Controller
```csharp
[Route("api/suppliers")]
[ApiController]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _service;

    [HttpGet]
    public async Task<IActionResult> GetSuppliers()
    {
        var suppliers = await _service.GetAllSuppliers();
        return Ok(suppliers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSupplier(int id)
    {
        var supplier = await _service.GetSupplierById(id);
        if (supplier == null) return NotFound();
        return Ok(supplier);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSupplier(SupplierCreateDto dto)
    {
        await _service.CreateSupplier(dto);
        return CreatedAtAction(nameof(GetSupplier), new { id = dto.Name });
    }
}
```

### Step 4: Create Commission Report
```csharp
public class CommissionReportService
{
    private readonly AppDbContext _context;

    public async Task<CommissionSummary> GetCommissionsBySupplier(DateTime startDate, DateTime endDate)
    {
        var result = await _context.Bookings
            .Where(b => b.CreatedAt >= startDate && b.CreatedAt <= endDate)
            .GroupBy(b => b.SupplierId)
            .Select(g => new CommissionBySupplier
            {
                SupplierId = g.Key,
                TotalCommission = g.Sum(b => b.Commission),
                BookingCount = g.Count()
            })
            .ToListAsync();

        return result;
    }
}
```

---

## 6. Best Practices

1. **Secure API Keys**
   - Use Azure Key Vault or environment variables
   - Never hardcode API keys
   - Encrypt sensitive data in the database

2. **Cache Supplier Data**
   - Cache hotel listings for 24 hours
   - Reduces API calls and improves performance
   - Use Redis for distributed caching

3. **Handle Rate Limiting**
   - Implement retry logic with exponential backoff
   - Add request throttling
   - Monitor supplier API limits

4. **Test Before Going Live**
   - Use supplier sandbox/test environments
   - Validate commission calculations
   - Test error handling

5. **Monitor & Report**
   - Track commissions by supplier and date
   - Create monthly earning reports
   - Monitor supplier performance metrics

6. **Error Handling**
   - Log all supplier API failures
   - Implement fallback strategies
   - Notify admins of integration issues

---

## 7. API Integration Example (Booking.com)

```csharp
public interface IBookingComClient
{
    Task<List<HotelDto>> SearchHotels(string city, DateTime checkIn, DateTime checkOut);
}

public class BookingComClient : IBookingComClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public BookingComClient(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["Suppliers:Booking:ApiKey"];
    }

    public async Task<List<HotelDto>> SearchHotels(string city, DateTime checkIn, DateTime checkOut)
    {
        var url = $"https://api.booking.com/v2/json/hotels" +
                  $"?city={city}&checkInDate={checkIn:yyyy-MM-dd}&checkOutDate={checkOut:yyyy-MM-dd}";

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("Authorization", $"Bearer {_apiKey}");

        var response = await _httpClient.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Booking.com API error: {response.StatusCode}");

        return JsonSerializer.Deserialize<List<HotelDto>>(json);
    }
}
```

---

## Summary

To add supplier integration to your hotel booking API:

1. ✅ Choose a supplier (Agoda, Booking.com, Expedia)
2. ✅ Create database tables for Supplier and Commission tracking
3. ✅ Build Supplier and Commission services
4. ✅ Integrate with supplier's API
5. ✅ Calculate commissions on each booking
6. ✅ Create reporting dashboard for earnings

**Next Steps:**
- Sign up for Agoda API (free tier available)
- Create the Supplier module following the structure above
- Build the commission calculation service
- Test with sandbox API before going live
