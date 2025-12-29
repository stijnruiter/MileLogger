using Microsoft.Maui.Controls;
using MileLogger.ViewModel;

namespace MileLogger.View;

public partial class RefuelingOverviewPage : ContentPage
{
    public RefuelingOverviewPage(RefuelingOverviewViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.ResetVehicles();
        _viewModel.ReloadNewBatch();
        _viewModel.AttachEvents();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.DetachEvents();
    }
    
    private readonly RefuelingOverviewViewModel _viewModel;
}