using System;
using MotorcycleManagementApi.Domain.ValueObjects;

namespace MotorcycleManagementApi.Domain.Entities;

public enum CnhType
{
    A,
    B,
    AandB
}

public class Courier
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public Cnpj Cnpj { get; private set; }
    public DateTime BirthDate { get; private set; }
    public string CnhNumber { get; private set; }
    public CnhType CnhType { get; private set; }
    public string? CnhImagePath { get; private set; }

    public Courier(string id, string name, Cnpj cnpj, DateTime birthDate, string cnhNumber, CnhType cnhType)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(cnhNumber))
            throw new ArgumentException("CNH number is required.", nameof(cnhNumber));
        if (cnhType != CnhType.A && cnhType != CnhType.B && cnhType != CnhType.AandB)
            throw new ArgumentException("Invalid CNH type.", nameof(cnhType));

        Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString() : id;
        Name = name.Trim();
        Cnpj = cnpj;
        BirthDate = birthDate.Date;
        CnhNumber = cnhNumber.Trim();
        CnhType = cnhType;
    }

    public void UpdateCnhImage(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Image path is required.", nameof(path));
        CnhImagePath = path;
    }
}
