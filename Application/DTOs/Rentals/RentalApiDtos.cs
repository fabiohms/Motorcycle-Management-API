using System;

namespace MotorcycleManagementApi.Application.DTOs.Rentals;

public class CreateRentalRequest
{
    public string entregador_id { get; set; } = string.Empty;
    public string moto_id { get; set; } = string.Empty;
    public DateTime data_inicio { get; set; }
    public DateTime data_termino { get; set; }
    public DateTime data_previsao_termino { get; set; }
    public int plano { get; set; }
}

public class CreateRentalResponse
{
    public string identificador { get; set; } = string.Empty;
    public decimal valor_diaria { get; set; }
    public string entregador_id { get; set; } = string.Empty;
    public string moto_id { get; set; } = string.Empty;
    public DateTime data_inicio { get; set; }
    public DateTime data_termino { get; set; }
    public DateTime data_previsao_termino { get; set; }
    public int plano { get; set; }
}

public class ReturnRentalRequest
{
    public DateTime data_devolucao { get; set; }
}

public class ReturnRentalResponse
{
    public DateTime data_devolucao { get; set; }
    public decimal valor_total { get; set; }
}