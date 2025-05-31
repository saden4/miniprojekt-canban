using Miniprojekt_Sparz.Core.ViewModels;

namespace Miniprojekt_Sparz.Pages;

public partial class ReportPage : ContentPage
{
	public ReportPage(ReportViewModel viewModel)
	{
        InitializeComponent();
		this.BindingContext = viewModel; 
    }
}