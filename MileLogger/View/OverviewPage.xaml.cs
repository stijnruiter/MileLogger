using Microsoft.Maui.Controls;
using MileLogger.ViewModel;

namespace MileLogger.View;

public partial class OverviewPage : ContentPage
{
    public OverviewPage(OverviewViewModel viewModel)
    {
        BindingContext = viewModel;
        _viewModel = viewModel;
        InitializeComponent();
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
    
    private readonly OverviewViewModel _viewModel;
}