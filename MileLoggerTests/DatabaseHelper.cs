using System;

namespace MileLoggerTests;

public record DateMileageDistance(DateTime Date, int Mileage, int DistanceSince)
{
    public static implicit operator DateMileageDistance((DateTime, int, int) val) =>  new(val.Item1, val.Item2, val.Item3);

    public override string ToString()
    {
        return $"{Date:yyyy-MM-dd}, {Mileage}, {DistanceSince}";
    }
}