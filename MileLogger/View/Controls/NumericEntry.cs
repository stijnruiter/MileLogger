using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MileLogger.View.Controls;

public class NumericEntry : Entry
{
    public NumericEntry()
    {
        Keyboard = Keyboard.Numeric;
        _lastValidValue = Value;

        TextChanged += OnTextChanged;
        Unfocused += OnUnfocused;
        
        Invalidate();
    }

    private static void OnValueChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        if (bindable is not NumericEntry control || control._isUpdating || newValue is not double newValueDouble)
            return;

        control._isUpdating = true;
        control._lastValidValue = newValueDouble;
        control.Text = control.Format(newValueDouble);
        control.IsValid = true;
        control.TextColor = control.ValidColor;
        control._isUpdating = false;
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isUpdating)
            return;

        if (double.TryParse(e.NewTextValue, NumberStyles.Number, CultureInfo.CurrentCulture, 
                out var value) && value <= MaxValue && value >= MinValue)
        {
            _isUpdating = true;
            Value = value;
            _lastValidValue = value;
            IsValid = true;
            _isUpdating = false;
            TextColor = ValidColor;
        }
        else
        {
            IsValid = false;
            TextColor = InvalidColor;
        }
    }

    private void OnUnfocused(object? sender, FocusEventArgs e)
    {
        Invalidate();
    }

    private void Invalidate()
    {
        if (_isUpdating)
            return;
        
        _isUpdating = true;

        // Reset text to last valid value
        Text = Format(_lastValidValue);

        IsValid = true;
        TextColor = ValidColor;
        _isUpdating = false;
    }

    private string Format(double value)
    {
        return Precision >= 0
            ? value.ToString($"F{Precision}", CultureInfo.CurrentCulture)
            : value.ToString(CultureInfo.CurrentCulture);
    }
    
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    
    public double MinValue
    {
        get => (double)GetValue(MinValueProperty);
        set => SetValue(MinValueProperty, value);
    }
    
    public double MaxValue
    {
        get => (double)GetValue(MaxValueProperty);
        set => SetValue(MaxValueProperty, value);
    }

    public int Precision
    {
        get => (int)GetValue(PrecisionProperty);
        set => SetValue(PrecisionProperty, value);
    }

    public bool IsValid
    {
        get => (bool)GetValue(IsValidProperty);
        private set => SetValue(IsValidProperty, value);
    }
    
    public Color InvalidColor
    {
        get => (Color)GetValue(InvalidColorProperty); 
        set => SetValue(InvalidColorProperty, value); 
    }
    
    public Color ValidColor
    {
        get => (Color)GetValue(ValidColorProperty); 
        set => SetValue(ValidColorProperty, value); 
    }
    
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value), typeof(double), typeof(NumericEntry), 0d, BindingMode.TwoWay,
        propertyChanged: OnValueChanged);

    public static readonly BindableProperty PrecisionProperty = BindableProperty.Create(
        nameof(Precision), typeof(int), typeof(NumericEntry), 0);

    public static readonly BindableProperty IsValidProperty = BindableProperty.Create(
        nameof(IsValid), typeof(bool), typeof(NumericEntry), true, BindingMode.OneWayToSource);
    
    public static readonly BindableProperty MinValueProperty = BindableProperty.Create(
        nameof(MinValue), typeof(double), typeof(NumericEntry), double.MinValue, BindingMode.OneWayToSource);
    
    public static readonly BindableProperty MaxValueProperty = BindableProperty.Create(
        nameof(MaxValue), typeof(double), typeof(NumericEntry), double.MaxValue, BindingMode.OneWayToSource);
    
    public static readonly BindableProperty InvalidColorProperty = BindableProperty.Create(
        nameof(InvalidColor), typeof(Color), typeof(NumericEntry), Colors.Red, BindingMode.OneWayToSource);

    public static readonly BindableProperty ValidColorProperty = BindableProperty.Create(
        nameof(ValidColor), typeof(Color), typeof(NumericEntry), Colors.Black, BindingMode.OneWayToSource);
    
    private bool _isUpdating;
    private double _lastValidValue;
}
