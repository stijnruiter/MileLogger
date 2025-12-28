using Microsoft.Maui.Controls;
using MileLogger.ViewModel;

namespace MileLogger.View;

public partial class OverviewPage : ContentPage
{
    public OverviewPage(OverviewViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}