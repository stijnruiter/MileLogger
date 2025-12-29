using Microsoft.Maui.Controls;
using MileLogger.ViewModel;

namespace MileLogger.View;

public partial class VehicleOverviewPage : ContentPage
{
    
    public VehicleOverviewPage(VehicleOverviewViewModel model)
    {
        InitializeComponent();
        BindingContext = model;
        _viewModel =  model;
    }
    
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Reload();
        _viewModel.AttachEvents();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.DetachEvents();
    }

    private readonly VehicleOverviewViewModel _viewModel;
}