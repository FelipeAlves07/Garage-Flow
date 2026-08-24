using GarageFlow.Enums;

namespace GarageFlow.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public List<Vehicle> Vehicles { get; set; } = new();
    public DateTime LastVisit { get; set; }
    public decimal TotalSpent { get; set; }
}

public class Vehicle
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Color { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public int Mileage { get; set; }
    public FuelLevel Fuel { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public VehicleStatus Status { get; set; }
    public int? CurrentBoxId { get; set; }
    public WorkshopBox? CurrentBox { get; set; }
    public DateTime? NextServiceKm { get; set; }
    public int NextServiceKmValue { get; set; }
    public List<WorkOrder> WorkOrders { get; set; } = new();
    public List<Inspection> Inspections { get; set; } = new();
}

public class WorkshopBox
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public WorkshopBoxStatus Status { get; set; }
    public int? VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public int? AssignedBoxId { get; set; }
    public WorkshopBox? AssignedBox { get; set; }
}

public class WorkOrder
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public WorkOrderStatus Status { get; set; }
    public DateTime EntryDate { get; set; }
    public DateTime? ExpectedDelivery { get; set; }
    public DateTime? ActualDelivery { get; set; }
    public string? Diagnosis { get; set; }
    public string? CustomerComplaint { get; set; }
    public List<ServiceItem> Services { get; set; } = new();
    public List<TimelineEvent> Timeline { get; set; } = new();
    public Inspection? Inspection { get; set; }
    public decimal TotalCost => Services.Where(s => s.Status != ServiceItemStatus.Cancelado).Sum(s => s.Price);
    public decimal ApprovedCost => Services.Where(s => s.Status == ServiceItemStatus.Concluido || s.Status == ServiceItemStatus.EmAndamento).Sum(s => s.Price);
}

public class ServiceItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int EstimatedMinutes { get; set; }
    public ServiceItemStatus Status { get; set; }
    public int WorkOrderId { get; set; }
    public WorkOrder? WorkOrder { get; set; }
}

public class Inspection
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public int? WorkOrderId { get; set; }
    public WorkOrder? WorkOrder { get; set; }
    public InspectionStatus Status { get; set; }
    public DateTime InspectionDate { get; set; }
    public FuelLevel FuelLevel { get; set; }
    public int Mileage { get; set; }
    public List<InspectionChecklistItem> Checklist { get; set; } = new();
    public List<InspectionDamage> Damages { get; set; } = new();
    public string? Notes { get; set; }
}

public class InspectionChecklistItem
{
    public int Id { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public bool IsOk { get; set; }
    public string? Observation { get; set; }
    public int InspectionId { get; set; }
}

public class InspectionDamage
{
    public int Id { get; set; }
    public string Region { get; set; } = string.Empty;
    public DamageSeverity Severity { get; set; }
    public string Description { get; set; } = string.Empty;
    public int InspectionId { get; set; }
}

public class TimelineEvent
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public int WorkOrderId { get; set; }
}

public class InventoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public int ReservedQuantity { get; set; }
    public int AvailableQuantity => StockQuantity - ReservedQuantity;
    public decimal CostPrice { get; set; }
    public decimal SellPrice { get; set; }
    public int MinStock { get; set; }
    public bool IsLowStock => AvailableQuantity <= MinStock;
}

public class Appointment
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }
    public TimeSpan ScheduledTime { get; set; }
    public int? AssignedBoxId { get; set; }
    public WorkshopBox? AssignedBox { get; set; }
    public int? AssignedEmployeeId { get; set; }
    public Employee? AssignedEmployee { get; set; }
    public AppointmentStatus Status { get; set; }
    public int EstimatedMinutes { get; set; }
}

public class Payment
{
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    public WorkOrder? WorkOrder { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaymentDate { get; set; }
    public bool IsPaid { get; set; }
}

public class WorkshopInfo
{
    public string Name { get; set; } = "GarageFlow Auto Center";
    public string Slogan { get; set; } = "Sua oficina em movimento.";
    public string Address { get; set; } = "Rua das Oficinas, 1234 - Industrial";
    public string Phone { get; set; } = "(31) 3456-7890";
    public int TotalBoxes { get; set; } = 6;
}
