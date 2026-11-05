using Mika2027.ViewModels;

namespace Mika2027.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterViewModel ViewModel { get; }

    public RegisterPage()
    {
        InitializeComponent();
        ViewModel = new RegisterViewModel();
        BindingContext = ViewModel;
    }
}