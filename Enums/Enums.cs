namespace GarageFlow.Enums;

public enum WorkOrderStatus
{
    Entrada = 0,
    Inspecao = 1,
    Diagnostico = 2,
    AguardandoAprovacao = 3,
    EmServico = 4,
    Finalizacao = 5,
    ProntoParaEntrega = 6,
    Entregue = 7
}

public enum VehicleStatus
{
    NoPatio = 0,
    EmServico = 1,
    AguardandoPeca = 2,
    Pronto = 3
}

public enum WorkshopBoxStatus
{
    Livre = 0,
    Ocupado = 1,
    Manutencao = 2
}

public enum PaymentMethod
{
    Dinheiro = 0,
    CartaoCredito = 1,
    CartaoDebito = 2,
    Pix = 3,
    Boleto = 4
}

public enum InspectionStatus
{
    Pendente = 0,
    EmAndamento = 1,
    Concluida = 2
}

public enum ServiceItemStatus
{
    Pendente = 0,
    EmAndamento = 1,
    Concluido = 2,
    Cancelado = 3
}

public enum AppointmentStatus
{
    Agendado = 0,
    EmAndamento = 1,
    Concluido = 2,
    Cancelado = 3,
    Remarcado = 4
}

public enum DamageSeverity
{
    Nenhum = 0,
    Leve = 1,
    Moderado = 2,
    Grave = 3
}

public enum FuelLevel
{
    Reserva = 0,
    UmQuarto = 1,
    Meio = 2,
    TresQuartos = 3,
    Cheio = 4
}
