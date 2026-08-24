using GarageFlow.Models;
using GarageFlow.Enums;

namespace GarageFlow.Services;

public class WorkshopService
{
    private readonly List<Vehicle> _vehicles = new();
    private readonly List<Customer> _customers = new();
    private readonly List<WorkOrder> _workOrders = new();
    private readonly List<WorkshopBox> _boxes = new();
    private readonly List<Employee> _employees = new();
    private readonly List<InventoryItem> _inventory = new();
    private readonly List<Appointment> _appointments = new();
    private readonly List<Payment> _payments = new();
    private readonly WorkshopInfo _workshopInfo = new();
    private int _nextWorkOrderId = 2419;
    private int _nextTimelineId = 100;

    public WorkshopService()
    {
        InitializeData();
    }

    public WorkshopInfo GetWorkshopInfo() => _workshopInfo;
    public List<Vehicle> GetVehicles() => _vehicles;
    public List<Customer> GetCustomers() => _customers;
    public List<WorkOrder> GetWorkOrders() => _workOrders;
    public List<WorkshopBox> GetBoxes() => _boxes;
    public List<Employee> GetEmployees() => _employees;
    public List<InventoryItem> GetInventory() => _inventory;
    public List<Appointment> GetAppointments() => _appointments;
    public List<Payment> GetPayments() => _payments;

    public Vehicle? GetVehicle(int id) => _vehicles.FirstOrDefault(v => v.Id == id);
    public Vehicle? GetVehicleByPlate(string plate) => _vehicles.FirstOrDefault(v => v.LicensePlate.Equals(plate, StringComparison.OrdinalIgnoreCase));
    public Customer? GetCustomer(int id) => _customers.FirstOrDefault(c => c.Id == id);
    public WorkOrder? GetWorkOrder(int id) => _workOrders.FirstOrDefault(wo => wo.Id == id);
    public WorkOrder? GetWorkOrderByNumber(string number) => _workOrders.FirstOrDefault(wo => wo.OrderNumber == number);
    public WorkshopBox? GetBox(int id) => _boxes.FirstOrDefault(b => b.Id == id);

    public List<Vehicle> GetVehiclesInYard() => _vehicles.Where(v => v.Status == VehicleStatus.NoPatio || v.Status == VehicleStatus.EmServico || v.Status == VehicleStatus.AguardandoPeca).ToList();

    public int GetVehicleCountByStatus(WorkOrderStatus status)
    {
        return status switch
        {
            WorkOrderStatus.Entrada => _workOrders.Count(wo => wo.Status == WorkOrderStatus.Entrada),
            WorkOrderStatus.Diagnostico => _workOrders.Count(wo => wo.Status == WorkOrderStatus.Diagnostico),
            WorkOrderStatus.AguardandoAprovacao => _workOrders.Count(wo => wo.Status == WorkOrderStatus.AguardandoAprovacao),
            WorkOrderStatus.EmServico => _workOrders.Count(wo => wo.Status == WorkOrderStatus.EmServico),
            WorkOrderStatus.Finalizacao => _workOrders.Count(wo => wo.Status == WorkOrderStatus.Finalizacao),
            WorkOrderStatus.ProntoParaEntrega => _workOrders.Count(wo => wo.Status == WorkOrderStatus.ProntoParaEntrega),
            _ => 0
        };
    }

    public List<WorkOrder> GetWorkOrdersByStatus(WorkOrderStatus status) => _workOrders.Where(wo => wo.Status == status).ToList();

    public void UpdateWorkOrderStatus(int workOrderId, WorkOrderStatus newStatus)
    {
        var wo = _workOrders.FirstOrDefault(w => w.Id == workOrderId);
        if (wo == null) return;

        wo.Status = newStatus;
        wo.Timeline.Add(new TimelineEvent
        {
            Id = _nextTimelineId++,
            Timestamp = DateTime.Now,
            Title = GetStatusTitle(newStatus),
            Description = $"Status alterado para {GetStatusTitle(newStatus)}",
            WorkOrderId = workOrderId
        });

        if (newStatus == WorkOrderStatus.ProntoParaEntrega && wo.Vehicle != null)
        {
            wo.Vehicle.Status = VehicleStatus.Pronto;
        }
        else if (newStatus == WorkOrderStatus.EmServico && wo.Vehicle != null)
        {
            wo.Vehicle.Status = VehicleStatus.EmServico;
        }
    }

    public void ApproveService(int workOrderId)
    {
        var wo = _workOrders.FirstOrDefault(w => w.Id == workOrderId);
        if (wo == null) return;

        wo.Status = WorkOrderStatus.EmServico;
        wo.Timeline.Add(new TimelineEvent
        {
            Id = _nextTimelineId++,
            Timestamp = DateTime.Now,
            Title = "Cliente aprovou",
            Description = "Serviços aprovados pelo cliente",
            WorkOrderId = workOrderId
        });

        if (wo.Vehicle != null)
            wo.Vehicle.Status = VehicleStatus.EmServico;
    }

    public void RejectService(int workOrderId)
    {
        var wo = _workOrders.FirstOrDefault(w => w.Id == workOrderId);
        if (wo == null) return;

        wo.Status = WorkOrderStatus.Diagnostico;
        wo.Timeline.Add(new TimelineEvent
        {
            Id = _nextTimelineId++,
            Timestamp = DateTime.Now,
            Title = "Cliente recusou",
            Description = "Serviços recusados pelo cliente",
            WorkOrderId = workOrderId
        });
    }

    public void AddServiceToOrder(int workOrderId, ServiceItem service)
    {
        var wo = _workOrders.FirstOrDefault(w => w.Id == workOrderId);
        if (wo == null) return;

        service.WorkOrderId = workOrderId;
        service.Status = ServiceItemStatus.Pendente;
        wo.Services.Add(service);
    }

    public void RemoveServiceFromOrder(int workOrderId, int serviceId)
    {
        var wo = _workOrders.FirstOrDefault(w => w.Id == workOrderId);
        if (wo == null) return;

        var service = wo.Services.FirstOrDefault(s => s.Id == serviceId);
        if (service != null)
        {
            service.Status = ServiceItemStatus.Cancelado;
        }
    }

    public void UpdateServiceStatus(int workOrderId, int serviceId, ServiceItemStatus status)
    {
        var wo = _workOrders.FirstOrDefault(w => w.Id == workOrderId);
        if (wo == null) return;

        var service = wo.Services.FirstOrDefault(s => s.Id == serviceId);
        if (service != null)
        {
            service.Status = status;
        }
    }

    public void MoveVehicleToBox(int vehicleId, int boxId)
    {
        var vehicle = _vehicles.FirstOrDefault(v => v.Id == vehicleId);
        var box = _boxes.FirstOrDefault(b => b.Id == boxId);
        if (vehicle == null || box == null) return;

        if (vehicle.CurrentBoxId.HasValue)
        {
            var oldBox = _boxes.FirstOrDefault(b => b.Id == vehicle.CurrentBoxId.Value);
            if (oldBox != null)
            {
                oldBox.Status = WorkshopBoxStatus.Livre;
                oldBox.VehicleId = null;
                oldBox.Vehicle = null;
                oldBox.EmployeeId = null;
                oldBox.Employee = null;
            }
        }

        vehicle.CurrentBoxId = boxId;
        vehicle.CurrentBox = box;
        box.Status = WorkshopBoxStatus.Ocupado;
        box.VehicleId = vehicleId;
        box.Vehicle = vehicle;
    }

    public void CreateNewEntry(Vehicle vehicle, Customer customer, List<InspectionDamage> damages, List<ServiceItem> services)
    {
        vehicle.Id = _vehicles.Count > 0 ? _vehicles.Max(v => v.Id) + 1 : 1;
        vehicle.Status = VehicleStatus.NoPatio;
        _vehicles.Add(vehicle);

        if (!_customers.Any(c => c.Id == customer.Id))
        {
            customer.Id = _customers.Count > 0 ? _customers.Max(c => c.Id) + 1 : 1;
            customer.Vehicles.Add(vehicle);
            _customers.Add(customer);
        }
        else
        {
            var existingCustomer = _customers.First(c => c.Id == customer.Id);
            existingCustomer.Vehicles.Add(vehicle);
            vehicle.CustomerId = existingCustomer.Id;
            vehicle.Customer = existingCustomer;
        }

        var inspection = new Inspection
        {
            Id = _workOrders.Count > 0 ? _workOrders.Max(w => w.Id) + 100 : 100,
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            Status = InspectionStatus.Concluida,
            InspectionDate = DateTime.Now,
            FuelLevel = vehicle.Fuel,
            Mileage = vehicle.Mileage,
            Damages = damages
        };

        var workOrder = new WorkOrder
        {
            Id = _nextWorkOrderId++,
            OrderNumber = $"OS #{_nextWorkOrderId - 1:D5}",
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            CustomerId = vehicle.CustomerId,
            Customer = vehicle.Customer,
            Status = WorkOrderStatus.Entrada,
            EntryDate = DateTime.Now,
            ExpectedDelivery = DateTime.Now.AddHours(8),
            Services = services,
            Inspection = inspection,
            Timeline = new List<TimelineEvent>
            {
                new TimelineEvent
                {
                    Id = _nextTimelineId++,
                    Timestamp = DateTime.Now,
                    Title = "Veículo recebido",
                    Description = $"Veículo {vehicle.Brand} {vehicle.Model} entrada na oficina",
                    WorkOrderId = _nextWorkOrderId - 1
                },
                new TimelineEvent
                {
                    Id = _nextTimelineId++,
                    Timestamp = DateTime.Now.AddMinutes(15),
                    Title = "Inspeção concluída",
                    Description = "Inspeção de entrada realizada",
                    WorkOrderId = _nextWorkOrderId - 1
                }
            }
        };

        foreach (var service in workOrder.Services)
        {
            service.WorkOrderId = workOrder.Id;
            service.WorkOrder = workOrder;
        }

        _workOrders.Add(workOrder);
    }

    public List<Vehicle> SearchVehicles(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return _vehicles;
        query = query.ToLower();
        return _vehicles.Where(v =>
            v.LicensePlate.ToLower().Contains(query) ||
            v.Brand.ToLower().Contains(query) ||
            v.Model.ToLower().Contains(query) ||
            (v.Customer?.Name.ToLower().Contains(query) ?? false)
        ).ToList();
    }

    public List<WorkOrder> SearchWorkOrders(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return _workOrders;
        query = query.ToLower();
        return _workOrders.Where(wo =>
            wo.OrderNumber.ToLower().Contains(query) ||
            wo.Vehicle?.LicensePlate.ToLower().Contains(query) == true ||
            wo.Customer?.Name.ToLower().Contains(query) == true ||
            wo.Vehicle?.Brand.ToLower().Contains(query) == true ||
            wo.Vehicle?.Model.ToLower().Contains(query) == true
        ).ToList();
    }

    public decimal GetTodayRevenue() => _payments.Where(p => p.PaymentDate.Date == DateTime.Today && p.IsPaid).Sum(p => p.Amount);
    public decimal GetOpenOrdersValue() => _workOrders.Where(wo => wo.Status != WorkOrderStatus.Entregue && wo.Status != WorkOrderStatus.ProntoParaEntrega).Sum(wo => wo.TotalCost);
    public decimal GetPendingReceivable() => _workOrders.Where(wo => wo.Status == WorkOrderStatus.ProntoParaEntrega).Sum(wo => wo.TotalCost);
    public decimal GetAverageTicket() => _payments.Any() ? _payments.Where(p => p.IsPaid).Average(p => p.Amount) : 0;

    public void RegisterPayment(int workOrderId, PaymentMethod method)
    {
        var wo = _workOrders.FirstOrDefault(w => w.Id == workOrderId);
        if (wo == null) return;

        _payments.Add(new Payment
        {
            Id = _payments.Count > 0 ? _payments.Max(p => p.Id) + 1 : 1,
            WorkOrderId = workOrderId,
            WorkOrder = wo,
            Amount = wo.TotalCost,
            Method = method,
            PaymentDate = DateTime.Now,
            IsPaid = true
        });

        wo.Status = WorkOrderStatus.Entregue;
        wo.ActualDelivery = DateTime.Now;
        if (wo.Vehicle != null)
            wo.Vehicle.Status = VehicleStatus.Pronto;

        wo.Timeline.Add(new TimelineEvent
        {
            Id = _nextTimelineId++,
            Timestamp = DateTime.Now,
            Title = "Pagamento registrado",
            Description = $"Pagamento de R$ {wo.TotalCost:F2} via {method}",
            WorkOrderId = workOrderId
        });
    }

    private string GetStatusTitle(WorkOrderStatus status) => status switch
    {
        WorkOrderStatus.Entrada => "Entrada",
        WorkOrderStatus.Inspecao => "Inspeção",
        WorkOrderStatus.Diagnostico => "Diagnóstico",
        WorkOrderStatus.AguardandoAprovacao => "Aguardando Aprovação",
        WorkOrderStatus.EmServico => "Em Serviço",
        WorkOrderStatus.Finalizacao => "Finalização",
        WorkOrderStatus.ProntoParaEntrega => "Pronto para Entrega",
        WorkOrderStatus.Entregue => "Entregue",
        _ => "Desconhecido"
    };

    private void InitializeData()
    {
        _employees.AddRange(new List<Employee>
        {
            new() { Id = 1, Name = "Rafael Mendes", Role = "Mecânico", Phone = "(31) 99876-5432", IsAvailable = true },
            new() { Id = 2, Name = "Lucas Rocha", Role = "Mecânico", Phone = "(31) 99765-4321", IsAvailable = true },
            new() { Id = 3, Name = "André Silva", Role = "Alinhamento", Phone = "(31) 99654-3210", IsAvailable = true },
            new() { Id = 4, Name = "Bruno Costa", Role = "Elétrica", Phone = "(31) 99543-2109", IsAvailable = true },
            new() { Id = 5, Name = "Carlos Eduardo", Role = "Funilaria", Phone = "(31) 99432-1098", IsAvailable = true }
        });

        _customers.AddRange(new List<Customer>
        {
            new() { Id = 1, Name = "Carlos Henrique", Phone = "(31) 99999-1234", Email = "carlos@email.com", Cpf = "123.456.789-00", LastVisit = DateTime.Today, TotalSpent = 4820 },
            new() { Id = 2, Name = "Mariana Souza", Phone = "(31) 99888-5678", Email = "mariana@email.com", Cpf = "987.654.321-00", LastVisit = DateTime.Today.AddDays(-11), TotalSpent = 1350 },
            new() { Id = 3, Name = "Ricardo Alves", Phone = "(31) 99777-9012", Email = "ricardo@email.com", Cpf = "456.789.123-00", LastVisit = DateTime.Today.AddDays(-15), TotalSpent = 2890 },
            new() { Id = 4, Name = "Fernanda Lima", Phone = "(31) 99666-3456", Email = "fernanda@email.com", Cpf = "321.654.987-00", LastVisit = DateTime.Today.AddDays(-5), TotalSpent = 5200 },
            new() { Id = 5, Name = "Bruno Nascimento", Phone = "(31) 99555-7890", Email = "bruno@email.com", Cpf = "789.123.456-00", LastVisit = DateTime.Today.AddDays(-20), TotalSpent = 890 },
            new() { Id = 6, Name = "Ana Paula Ferreira", Phone = "(31) 99444-1234", Email = "ana@email.com", Cpf = "654.321.987-00", LastVisit = DateTime.Today.AddDays(-3), TotalSpent = 3450 }
        });

        _vehicles.AddRange(new List<Vehicle>
        {
            new() { Id = 1, Brand = "Toyota", Model = "Corolla", Version = "XEi", Year = 2023, Color = "Prata", LicensePlate = "QWE-4D21", Mileage = 58420, Fuel = FuelLevel.Meio, CustomerId = 1, Customer = _customers[0], Status = VehicleStatus.EmServico, NextServiceKmValue = 63000 },
            new() { Id = 2, Brand = "Honda", Model = "Civic", Version = "Touring", Year = 2022, Color = "Branco", LicensePlate = "ABC-8F72", Mileage = 42150, Fuel = FuelLevel.TresQuartos, CustomerId = 2, Customer = _customers[1], Status = VehicleStatus.NoPatio, NextServiceKmValue = 45000 },
            new() { Id = 3, Brand = "Volkswagen", Model = "T-Cross", Version = "Highline", Year = 2024, Color = "Azul", LicensePlate = "XYZ-1A23", Mileage = 15200, Fuel = FuelLevel.Cheio, CustomerId = 3, Customer = _customers[2], Status = VehicleStatus.EmServico, NextServiceKmValue = 20000 },
            new() { Id = 4, Brand = "Jeep", Model = "Compass", Version = "Longitude", Year = 2023, Color = "Preto", LicensePlate = "DEF-5G89", Mileage = 31800, Fuel = FuelLevel.UmQuarto, CustomerId = 1, Customer = _customers[0], Status = VehicleStatus.NoPatio, NextServiceKmValue = 35000 },
            new() { Id = 5, Brand = "Chevrolet", Model = "Onix", Version = "Premier", Year = 2022, Color = "Vermelho", LicensePlate = "GHI-2J45", Mileage = 67300, Fuel = FuelLevel.Meio, CustomerId = 4, Customer = _customers[3], Status = VehicleStatus.NoPatio, NextServiceKmValue = 70000 },
            new() { Id = 6, Brand = "Hyundai", Model = "Creta", Version = "Platinum", Year = 2024, Color = "Cinza", LicensePlate = "JKL-9M12", Mileage = 8900, Fuel = FuelLevel.Cheio, CustomerId = 5, Customer = _customers[4], Status = VehicleStatus.EmServico, NextServiceKmValue = 10000 },
            new() { Id = 7, Brand = "Fiat", Model = "Pulse", Version = "Audace", Year = 2023, Color = "Verde", LicensePlate = "MNO-3P67", Mileage = 22400, Fuel = FuelLevel.TresQuartos, CustomerId = 6, Customer = _customers[5], Status = VehicleStatus.NoPatio, NextServiceKmValue = 25000 },
            new() { Id = 8, Brand = "Volkswagen", Model = "Nivus", Version = "Highline", Year = 2024, Color = "Branco", LicensePlate = "RST-7V89", Mileage = 5600, Fuel = FuelLevel.Cheio, CustomerId = 2, Customer = _customers[1], Status = VehicleStatus.NoPatio, NextServiceKmValue = 10000 }
        });

        _boxes.AddRange(new List<WorkshopBox>
        {
            new() { Id = 1, Name = "BOX 01", Status = WorkshopBoxStatus.Ocupado, VehicleId = 1, Vehicle = _vehicles[0], EmployeeId = 1, Employee = _employees[0] },
            new() { Id = 2, Name = "BOX 02", Status = WorkshopBoxStatus.Livre },
            new() { Id = 3, Name = "BOX 03", Status = WorkshopBoxStatus.Livre },
            new() { Id = 4, Name = "BOX 04", Status = WorkshopBoxStatus.Ocupado, VehicleId = 6, Vehicle = _vehicles[5], EmployeeId = 2, Employee = _employees[1] },
            new() { Id = 5, Name = "BOX 05", Status = WorkshopBoxStatus.Livre },
            new() { Id = 6, Name = "BOX 06", Status = WorkshopBoxStatus.Manutencao }
        });

        _workOrders.AddRange(new List<WorkOrder>
        {
            new()
            {
                Id = 2418,
                OrderNumber = "OS #02418",
                VehicleId = 1,
                Vehicle = _vehicles[0],
                CustomerId = 1,
                Customer = _customers[0],
                Status = WorkOrderStatus.EmServico,
                EntryDate = DateTime.Today.AddHours(9).AddMinutes(15),
                ExpectedDelivery = DateTime.Today.AddHours(16).AddMinutes(30),
                CustomerComplaint = "Ruído na dianteira ao passar em irregularidades.",
                Diagnosis = "Folga identificada no conjunto dianteiro. Pastilhas dianteiras próximas ao limite.",
                Services = new List<ServiceItem>
                {
                    new() { Id = 1, Name = "Troca de óleo", Price = 180, EstimatedMinutes = 30, Status = ServiceItemStatus.Concluido, WorkOrderId = 2418 },
                    new() { Id = 2, Name = "Filtro de óleo", Price = 65, EstimatedMinutes = 10, Status = ServiceItemStatus.Concluido, WorkOrderId = 2418 },
                    new() { Id = 3, Name = "Alinhamento", Price = 120, EstimatedMinutes = 45, Status = ServiceItemStatus.EmAndamento, WorkOrderId = 2418 },
                    new() { Id = 4, Name = "Balanceamento", Price = 90, EstimatedMinutes = 40, Status = ServiceItemStatus.Pendente, WorkOrderId = 2418 },
                    new() { Id = 5, Name = "Mão de obra", Price = 250, EstimatedMinutes = 120, Status = ServiceItemStatus.EmAndamento, WorkOrderId = 2418 }
                },
                Timeline = new List<TimelineEvent>
                {
                    new() { Id = 1, Timestamp = DateTime.Today.AddHours(9).AddMinutes(15), Title = "Veículo recebido", WorkOrderId = 2418 },
                    new() { Id = 2, Timestamp = DateTime.Today.AddHours(9).AddMinutes(28), Title = "Inspeção concluída", WorkOrderId = 2418 },
                    new() { Id = 3, Timestamp = DateTime.Today.AddHours(10).AddMinutes(5), Title = "Diagnóstico iniciado", WorkOrderId = 2418 },
                    new() { Id = 4, Timestamp = DateTime.Today.AddHours(10).AddMinutes(42), Title = "Novo serviço recomendado", Description = "Pastilhas dianteiras", WorkOrderId = 2418 },
                    new() { Id = 5, Timestamp = DateTime.Today.AddHours(10).AddMinutes(45), Title = "Aguardando aprovação", WorkOrderId = 2418 },
                    new() { Id = 6, Timestamp = DateTime.Today.AddHours(11).AddMinutes(8), Title = "Cliente aprovou", WorkOrderId = 2418 },
                    new() { Id = 7, Timestamp = DateTime.Today.AddHours(11).AddMinutes(15), Title = "Serviço iniciado", WorkOrderId = 2418 }
                }
            },
            new()
            {
                Id = 2419,
                OrderNumber = "OS #02419",
                VehicleId = 2,
                Vehicle = _vehicles[1],
                CustomerId = 2,
                Customer = _customers[1],
                Status = WorkOrderStatus.Diagnostico,
                EntryDate = DateTime.Today.AddHours(8).AddMinutes(30),
                ExpectedDelivery = DateTime.Today.AddHours(17),
                CustomerComplaint = "Freios fazendo ruído ao frear.",
                Services = new List<ServiceItem>(),
                Timeline = new List<TimelineEvent>
                {
                    new() { Id = 10, Timestamp = DateTime.Today.AddHours(8).AddMinutes(30), Title = "Veículo recebido", WorkOrderId = 2419 },
                    new() { Id = 11, Timestamp = DateTime.Today.AddHours(8).AddMinutes(45), Title = "Inspeção concluída", WorkOrderId = 2419 },
                    new() { Id = 12, Timestamp = DateTime.Today.AddHours(9).AddMinutes(15), Title = "Diagnóstico iniciado", WorkOrderId = 2419 }
                }
            },
            new()
            {
                Id = 2420,
                OrderNumber = "OS #02420",
                VehicleId = 3,
                Vehicle = _vehicles[2],
                CustomerId = 3,
                Customer = _customers[2],
                Status = WorkOrderStatus.AguardandoAprovacao,
                EntryDate = DateTime.Today.AddHours(10),
                ExpectedDelivery = DateTime.Today.AddHours(16),
                CustomerComplaint = "Manutenção preventiva programada.",
                Diagnosis = "Revisão completa identificou necessidade de troca de pastilhas dianteiras.",
                Services = new List<ServiceItem>
                {
                    new() { Id = 6, Name = "Troca de pastilhas dianteiras", Price = 280, EstimatedMinutes = 60, Status = ServiceItemStatus.Pendente, WorkOrderId = 2420 },
                    new() { Id = 7, Name = "Mão de obra", Price = 120, EstimatedMinutes = 60, Status = ServiceItemStatus.Pendente, WorkOrderId = 2420 }
                },
                Timeline = new List<TimelineEvent>
                {
                    new() { Id = 20, Timestamp = DateTime.Today.AddHours(10), Title = "Veículo recebido", WorkOrderId = 2420 },
                    new() { Id = 21, Timestamp = DateTime.Today.AddHours(10).AddMinutes(15), Title = "Inspeção concluída", WorkOrderId = 2420 },
                    new() { Id = 22, Timestamp = DateTime.Today.AddHours(10).AddMinutes(45), Title = "Diagnóstico concluído", WorkOrderId = 2420 },
                    new() { Id = 23, Timestamp = DateTime.Today.AddHours(11), Title = "Aguardando aprovação", Description = "Orçamento enviado ao cliente", WorkOrderId = 2420 }
                }
            },
            new()
            {
                Id = 2421,
                OrderNumber = "OS #02421",
                VehicleId = 6,
                Vehicle = _vehicles[5],
                CustomerId = 5,
                Customer = _customers[4],
                Status = WorkOrderStatus.Finalizacao,
                EntryDate = DateTime.Today.AddHours(7).AddMinutes(45),
                ExpectedDelivery = DateTime.Today.AddHours(14),
                CustomerComplaint = "Revisão geral de 10.000 km.",
                Services = new List<ServiceItem>
                {
                    new() { Id = 8, Name = "Revisão 10.000 km", Price = 350, EstimatedMinutes = 90, Status = ServiceItemStatus.Concluido, WorkOrderId = 2421 },
                    new() { Id = 9, Name = "Troca de óleo", Price = 180, EstimatedMinutes = 30, Status = ServiceItemStatus.Concluido, WorkOrderId = 2421 },
                    new() { Id = 10, Name = "Filtro de óleo", Price = 65, EstimatedMinutes = 10, Status = ServiceItemStatus.Concluido, WorkOrderId = 2421 },
                    new() { Id = 11, Name = "Mão de obra", Price = 200, EstimatedMinutes = 90, Status = ServiceItemStatus.Concluido, WorkOrderId = 2421 }
                },
                Timeline = new List<TimelineEvent>
                {
                    new() { Id = 30, Timestamp = DateTime.Today.AddHours(7).AddMinutes(45), Title = "Veículo recebido", WorkOrderId = 2421 },
                    new() { Id = 31, Timestamp = DateTime.Today.AddHours(8), Title = "Inspeção concluída", WorkOrderId = 2421 },
                    new() { Id = 32, Timestamp = DateTime.Today.AddHours(8).AddMinutes(30), Title = "Serviço iniciado", WorkOrderId = 2421 },
                    new() { Id = 33, Timestamp = DateTime.Today.AddHours(11).AddMinutes(45), Title = "Serviços concluídos", WorkOrderId = 2421 },
                    new() { Id = 34, Timestamp = DateTime.Today.AddHours(12), Title = "Finalização", WorkOrderId = 2421 }
                }
            },
            new()
            {
                Id = 2422,
                OrderNumber = "OS #02422",
                VehicleId = 5,
                Vehicle = _vehicles[4],
                CustomerId = 4,
                Customer = _customers[3],
                Status = WorkOrderStatus.ProntoParaEntrega,
                EntryDate = DateTime.Today.AddDays(-1).AddHours(9),
                ExpectedDelivery = DateTime.Today.AddHours(10),
                ActualDelivery = null,
                CustomerComplaint = "Check-list de revisão.",
                Services = new List<ServiceItem>
                {
                    new() { Id = 12, Name = "Revisão preventiva", Price = 350, EstimatedMinutes = 90, Status = ServiceItemStatus.Concluido, WorkOrderId = 2422 },
                    new() { Id = 13, Name = "Alinhamento", Price = 120, EstimatedMinutes = 45, Status = ServiceItemStatus.Concluido, WorkOrderId = 2422 },
                    new() { Id = 14, Name = "Balanceamento", Price = 90, EstimatedMinutes = 40, Status = ServiceItemStatus.Concluido, WorkOrderId = 2422 },
                    new() { Id = 15, Name = "Mão de obra", Price = 250, EstimatedMinutes = 120, Status = ServiceItemStatus.Concluido, WorkOrderId = 2422 }
                },
                Timeline = new List<TimelineEvent>
                {
                    new() { Id = 40, Timestamp = DateTime.Today.AddDays(-1).AddHours(9), Title = "Veículo recebido", WorkOrderId = 2422 },
                    new() { Id = 41, Timestamp = DateTime.Today.AddDays(-1).AddHours(9).AddMinutes(20), Title = "Inspeção concluída", WorkOrderId = 2422 },
                    new() { Id = 42, Timestamp = DateTime.Today.AddDays(-1).AddHours(10), Title = "Serviço iniciado", WorkOrderId = 2422 },
                    new() { Id = 43, Timestamp = DateTime.Today.AddDays(-1).AddHours(13).AddMinutes(30), Title = "Serviços concluídos", WorkOrderId = 2422 },
                    new() { Id = 44, Timestamp = DateTime.Today.AddDays(-1).AddHours(14), Title = "Pronto para entrega", WorkOrderId = 2422 }
                }
            }
        });

        _inventory.AddRange(new List<InventoryItem>
        {
            new() { Id = 1, Name = "Óleo 5W30", Code = "OL-5W30", Brand = "Mobil", StockQuantity = 24, ReservedQuantity = 6, CostPrice = 35, SellPrice = 65, MinStock = 5 },
            new() { Id = 2, Name = "Filtro de óleo Corolla", Code = "FT-COR-01", Brand = "Toyota", StockQuantity = 8, ReservedQuantity = 2, CostPrice = 25, SellPrice = 45, MinStock = 3 },
            new() { Id = 3, Name = "Pastilha Civic", Code = "PT-CIV-01", Brand = "Honda", StockQuantity = 4, ReservedQuantity = 3, CostPrice = 80, SellPrice = 140, MinStock = 3 },
            new() { Id = 4, Name = "Correia dentada", Code = "CR-DNT-01", Brand = "Gates", StockQuantity = 6, ReservedQuantity = 1, CostPrice = 45, SellPrice = 85, MinStock = 2 },
            new() { Id = 5, Name = "Filtro de ar", Code = "FT-AR-01", Brand = "Mahle", StockQuantity = 12, ReservedQuantity = 2, CostPrice = 20, SellPrice = 40, MinStock = 4 },
            new() { Id = 6, Name = "Fluido de freio", Code = "FL-FRE-01", Brand = "DOT 4", StockQuantity = 15, ReservedQuantity = 3, CostPrice = 15, SellPrice = 30, MinStock = 5 },
            new() { Id = 7, Name = "Filtro de óleo Civic", Code = "FT-CIV-02", Brand = "Honda", StockQuantity = 2, ReservedQuantity = 1, CostPrice = 28, SellPrice = 50, MinStock = 3 },
            new() { Id = 8, Name = "Pastilha Corolla", Code = "PT-COR-01", Brand = "Toyota", StockQuantity = 1, ReservedQuantity = 0, CostPrice = 85, SellPrice = 150, MinStock = 3 }
        });

        _appointments.AddRange(new List<Appointment>
        {
            new() { Id = 1, VehicleId = 4, Vehicle = _vehicles[3], CustomerId = 1, Customer = _customers[0], ServiceName = "Revisão", ScheduledDate = DateTime.Today, ScheduledTime = new TimeSpan(8, 0, 0), AssignedBoxId = 1, AssignedBox = _boxes[0], AssignedEmployee = _employees[0], Status = AppointmentStatus.Agendado, EstimatedMinutes = 90 },
            new() { Id = 2, VehicleId = 2, Vehicle = _vehicles[1], CustomerId = 2, Customer = _customers[1], ServiceName = "Freios", ScheduledDate = DateTime.Today, ScheduledTime = new TimeSpan(9, 0, 0), AssignedBoxId = 3, AssignedBox = _boxes[2], AssignedEmployee = _employees[1], Status = AppointmentStatus.Agendado, EstimatedMinutes = 120 },
            new() { Id = 3, VehicleId = 5, Vehicle = _vehicles[4], CustomerId = 4, Customer = _customers[3], ServiceName = "Diagnóstico", ScheduledDate = DateTime.Today, ScheduledTime = new TimeSpan(10, 30, 0), AssignedBoxId = 4, AssignedBox = _boxes[3], AssignedEmployee = _employees[2], Status = AppointmentStatus.Agendado, EstimatedMinutes = 60 },
            new() { Id = 4, VehicleId = 7, Vehicle = _vehicles[6], CustomerId = 6, Customer = _customers[5], ServiceName = "Alinhamento", ScheduledDate = DateTime.Today, ScheduledTime = new TimeSpan(13, 0, 0), AssignedBoxId = 2, AssignedBox = _boxes[1], AssignedEmployee = _employees[2], Status = AppointmentStatus.Agendado, EstimatedMinutes = 45 },
            new() { Id = 5, VehicleId = 8, Vehicle = _vehicles[7], CustomerId = 2, Customer = _customers[1], ServiceName = "Revisão", ScheduledDate = DateTime.Today, ScheduledTime = new TimeSpan(14, 0, 0), AssignedBoxId = 5, AssignedBox = _boxes[4], AssignedEmployee = _employees[0], Status = AppointmentStatus.Agendado, EstimatedMinutes = 90 }
        });
    }
}
