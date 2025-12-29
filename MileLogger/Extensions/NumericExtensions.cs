using System;

namespace MileLogger.Extensions;

public static class NumericExtensions
{
    public static decimal ToDecimal(this double value, int decimalPlaces = 2)
    {
        return Convert.ToDecimal(double.Round(value, decimalPlaces, MidpointRounding.AwayFromZero));
    }

    public static int ToInt(this double value)
    {
        return Convert.ToInt32(double.Round(value, MidpointRounding.AwayFromZero));
    }

    public static double ToDouble(this decimal value)
    {
        return Convert.ToDouble(value);
    }

    public static double ToDouble(this int value)
    {
        return Convert.ToDouble(value);
    }

    public static double ComputeEfficiency(decimal volume, int mileage)
    {
        return (double)volume / mileage * 100;
    }
}