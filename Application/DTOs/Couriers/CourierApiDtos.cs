using System;

namespace MotorcycleManagementApi.Application.DTOs.Couriers;

public class CreateCourierRequest
{
    public string identificador { get; set; } = string.Empty;
    public string nome { get; set; } = string.Empty;
    public string cnpj { get; set; } = string.Empty;
    public DateTime data_nascimento { get; set; }
    public string numero_cnh { get; set; } = string.Empty;
    public string tipo_cnh { get; set; } = string.Empty;
    public string? imagem_cnh { get; set; } = string.Empty; // Base64 string
}

public class CreateCourierResponse
{
    public string identificador { get; set; } = string.Empty;
    public string nome { get; set; } = string.Empty;
    public string cnpj { get; set; } = string.Empty;
    public DateTime data_nascimento { get; set; }
    public string numero_cnh { get; set; } = string.Empty;
    public string tipo_cnh { get; set; } = string.Empty;
}

public class UpdateCnhImageApiRequest
{
    public string imagem_cnh { get; set; } = string.Empty; // Base64 string
}