using MileLogger.ViewModel;

namespace MileLogger.View;

public partial class RefuelingPage
{
    public RefuelingPage(RefuelingViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}