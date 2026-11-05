using Mika2027.ViewModels;

namespace Mika2027.Views;

public partial class LoginPage : ContentPage
{
    public LoginViewModel ViewModel { get; }

    public LoginPage()
    {
        InitializeComponent();
        ViewModel = new LoginViewModel();
        BindingContext = ViewModel;
    }
}