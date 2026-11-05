using Mika2027.ViewModels;

namespace Mika2027.Views;

public partial class NewInventoryPage : ContentPage
{
    public NewInventoryViewModel ViewModel { get; }

    public NewInventoryPage()
    {
        InitializeComponent();

        ViewModel = new NewInventoryViewModel();
        BindingContext = ViewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        ViewModel.Refresh();
    }
}