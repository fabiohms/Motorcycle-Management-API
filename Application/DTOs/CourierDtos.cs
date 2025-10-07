using System;
using MotorcycleManagementApi.Domain.Entities;

namespace MotorcycleManagementApi.Application.DTOs;

public record RegisterCourierRequest(string Id, string Name, string Cnpj, DateTime BirthDate, string CnhNumber, CnhType CnhType);
public record UpdateCnhImageRequest(string CourierId, string FileName);
