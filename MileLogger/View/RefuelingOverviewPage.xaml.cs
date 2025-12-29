using Microsoft.Maui.Controls;
using MileLogger.ViewModel;

namespace MileLogger.View;

public partial class RefuelingOverviewPage : ContentPage
{
    public RefuelingOverviewPage(RefuelingOverviewViewModel  viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}