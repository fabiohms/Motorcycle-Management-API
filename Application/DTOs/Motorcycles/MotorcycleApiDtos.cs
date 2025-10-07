using System;

namespace MotorcycleManagementApi.Application.DTOs.Motorcycles;

public class CreateMotorcycleRequest
{
    public string identificador { get; set; } = string.Empty;
    public int ano { get; set; }
    public string modelo { get; set; } = string.Empty;
    public string placa { get; set; } = string.Empty;
}

public class CreateMotorcycleResponse
{
    public string identificador { get; set; } = string.Empty;
    public int ano { get; set; }
    public string modelo { get; set; } = string.Empty;
    public string placa { get; set; } = string.Empty;
}

public class MotorcycleDto
{
    public string identificador { get; set; } = string.Empty;
    public int ano { get; set; }
    public string modelo { get; set; } = string.Empty;
    public string placa { get; set; } = string.Empty;
}

public class UpdatePlateRequest
{
    public string placa { get; set; } = string.Empty;
}