using Mika2027.ViewModels;

namespace Mika2027.Views;

public partial class AddNewYarnPage : ContentPage
{
    public AddNewYarnViewModel ViewModel { get; }

    public AddNewYarnPage()
    {
        InitializeComponent();
        ViewModel = new AddNewYarnViewModel();
        BindingContext = ViewModel;
    }
}