using System;

namespace MotorcycleManagementApi.Domain.Entities;

public class Motorcycle
{
    public string Id { get; private set; }
    public int Year { get; private set; }
    public string Model { get; private set; }
    public string Plate { get; private set; }

    public Motorcycle(string id, int year, string model, string plate)
    {
        if (year < 1900 || year > DateTime.UtcNow.Year + 1)
            throw new ArgumentOutOfRangeException(nameof(year), "Invalid year.");
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model is required.", nameof(model));
        if (string.IsNullOrWhiteSpace(plate))
            throw new ArgumentException("Plate is required.", nameof(plate));

        Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString() : id;
        Year = year;
        Model = model.Trim();
        Plate = plate.Trim().ToUpperInvariant();
    }

    public void ChangePlate(string newPlate)
    {
        if (string.IsNullOrWhiteSpace(newPlate))
            throw new ArgumentException("Plate is required.", nameof(newPlate));
        Plate = newPlate.Trim().ToUpperInvariant();
    }
}