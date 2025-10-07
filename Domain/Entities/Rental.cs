using System;
using System.Collections.Generic;
using System.Linq;

namespace MotorcycleManagementApi.Domain.Entities;

public enum RentalPlan
{
    Days7 = 7,
    Days15 = 15,
    Days30 = 30,
    Days45 = 45,
    Days50 = 50
}

public static class RentalPricing
{
    public static decimal GetDailyPrice(RentalPlan plan) => plan switch
    {
        RentalPlan.Days7 => 30m,
        RentalPlan.Days15 => 28m,
        RentalPlan.Days30 => 22m,
        RentalPlan.Days45 => 20m,
        RentalPlan.Days50 => 18m,
        _ => throw new ArgumentOutOfRangeException(nameof(plan))
    };

    public static decimal GetEarlyReturnPenaltyPercent(RentalPlan plan) => plan switch
    {
        RentalPlan.Days7 => 0.20m,
        RentalPlan.Days15 => 0.40m,
        _ => 0m
    };
}

public class Rental
{
    public string Id { get; private set; }
    public string MotorcycleId { get; private set; }
    public string CourierId { get; private set; }
    public RentalPlan Plan { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public DateTime ExpectedEndDate { get; private set; }

    public Rental(string id, string motorcycleId, string courierId, RentalPlan plan, DateTime createdAt)
    {
        if (plan != RentalPlan.Days7 && plan != RentalPlan.Days15 && plan != RentalPlan.Days30 && plan != RentalPlan.Days45 && plan != RentalPlan.Days50)
            throw new ArgumentException("Invalid plan.", nameof(plan));

        Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString() : id;
        MotorcycleId = motorcycleId;
        CourierId = courierId;
        Plan = plan;
        CreatedAt = createdAt.Date;
        StartDate = CreatedAt.AddDays(1);
        ExpectedEndDate = StartDate.AddDays((int)plan);
        EndDate = ExpectedEndDate; // default
    }

    public decimal CalculateTotal(DateTime? returnDate)
    {
        var daily = RentalPricing.GetDailyPrice(Plan);
        var totalDays = (ExpectedEndDate - StartDate).Days;
        var baseTotal = totalDays * daily;

        if (returnDate == null || returnDate.Value.Date == ExpectedEndDate.Date)
            return baseTotal;

        var actual = returnDate.Value.Date;
        if (actual < ExpectedEndDate.Date)
        {
            var usedDays = (actual - StartDate).Days;
            if (usedDays < 0) usedDays = 0;
            var unusedDays = totalDays - usedDays;
            var penaltyPercent = RentalPricing.GetEarlyReturnPenaltyPercent(Plan);
            var penalty = penaltyPercent * (unusedDays * daily);
            return (usedDays * daily) + penalty;
        }
        else
        {
            var extraDays = (actual - ExpectedEndDate.Date).Days;
            return baseTotal + (extraDays * 50m);
        }
    }
}
