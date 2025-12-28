using Microsoft.Maui.Controls;
using MileLogger.ViewModel;

namespace MileLogger.View;

public partial class VehiclePage : ContentPage
{
    public VehiclePage(VehicleViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}