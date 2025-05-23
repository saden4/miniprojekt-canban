using Miniprojekt_Sparz.ViewModels;

namespace Miniprojekt_Sparz
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            this.BindingContext = viewModel;
        }

        
    }

}
