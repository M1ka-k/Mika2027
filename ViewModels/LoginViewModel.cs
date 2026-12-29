using System.Text.RegularExpressions;
using System.Windows.Input;
using Mika2027.Helper;
using Mika2027.Services;

namespace Mika2027.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        #region Constants

        private const string EmailPattern = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
        private const string PassPattern = @"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[a-zA-Z]).{8,}$";

        #endregion

        #region Backing Fields

        private string userName = "";
        private string password = "";
        private bool isPasswordVisible;
        private string errorGeneral = "";
        private string errorName = "";
        private string errorPass = "";

        #endregion

        #region Getters & Setters

        public string UserName
        {
            get => userName;
            set { 
                if (userName == value) return;
                userName = value;
                OnPropertyChanged();
                }
        }

        public string Password
        {
            get => password;
            set { 
                if (password == value) return;
                password = value;
                OnPropertyChanged();
            }
        }

        public bool IsPasswordVisible
        {
            get => isPasswordVisible;
            set
            {
                if (isPasswordVisible == value) return;
                isPasswordVisible = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PasswordIcon));
            }
        }

        public string PasswordIcon
        {
            get
            {
                if (IsPasswordVisible)
                {
                    return "visibility";
                }
                else
                {
                    return "visibility_off";
                }
            }
        }

        public string ErrorGeneral
        {
            get => errorGeneral;
            set { 
                if (errorGeneral == value) return;
                errorGeneral = value;
                OnPropertyChanged(); 
            }
        }

        public string ErrorName
        {
            get => errorName;
            set { 
                if (errorName == value)
                    return; 
                errorName = value;
                OnPropertyChanged(); 
            }
        }

        public string ErrorPass
        {
            get => errorPass;
            set { 
                if (errorPass == value)
                    return; errorPass = value;
                OnPropertyChanged();
            }
        }



        #endregion

        #region Commands

        public ICommand LoginCommand { get; }
        public ICommand TogglePasswordCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        #endregion

        #region Constructor

        public LoginViewModel()
        {
            LoginCommand = new Command(async () => await TryLogin());
            TogglePasswordCommand = new Command(() => IsPasswordVisible = !IsPasswordVisible);
            GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));
        }

        #endregion

        #region Methods

        private async Task TryLogin()
        {
            ErrorGeneral = "";
            ErrorName = "";
            ErrorPass = "";

            if (string.IsNullOrEmpty(UserName))
                ErrorName = "Please enter your email";

            if (string.IsNullOrEmpty(Password))
                ErrorPass = "Please enter your password";

            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
                return;

            bool isValidEmail = Regex.IsMatch(UserName, EmailPattern);
            bool isValidPass = Regex.IsMatch(Password, PassPattern);

            if (!isValidEmail) 
                ErrorName = "Incorrect Email Format";
            if (!isValidPass) 
                ErrorPass = "Incorrect Password Format";

            if (!isValidEmail || !isValidPass)
                return;

            bool isAuthenticated = await DataRepo.Instance.CheckUserAuth(UserName, Password);

            if (!isAuthenticated)
            {
                ErrorGeneral = "Username or password is wrong";
                return;
            }

            await Shell.Current.GoToAsync("//MainPage");
        }

        #endregion
    }
}