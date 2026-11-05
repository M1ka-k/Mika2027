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

        private string _userName = "";
        private string _password = "";
        private bool _isPasswordVisible;
        private string _errorGeneral = "";
        private string _errorName = "";
        private string _errorPass = "";
        private bool _isBusy;

        #endregion

        #region Getters & Setters

        public string UserName
        {
            get => _userName;
            set { 
                if (_userName == value) return;
                _userName = value;
                OnPropertyChanged();
                }
        }

        public string Password
        {
            get => _password;
            set { 
                if (_password == value) return;
                _password = value;
                OnPropertyChanged();
            }
        }

        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set
            {
                if (_isPasswordVisible == value) return;
                _isPasswordVisible = value;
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
            get => _errorGeneral;
            set { 
                if (_errorGeneral == value) return;
                _errorGeneral = value;
                OnPropertyChanged(); 
            }
        }

        public string ErrorName
        {
            get => _errorName;
            set { 
                if (_errorName == value)
                    return; 
                _errorName = value;
                OnPropertyChanged(); 
            }
        }

        public string ErrorPass
        {
            get => _errorPass;
            set { 
                if (_errorPass == value)
                    return; _errorPass = value;
                OnPropertyChanged();
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { if (_isBusy == value)
                    return;
                _isBusy = value;
                OnPropertyChanged(); }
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
            LoginCommand = new Command(async () => await LoginAsync());
            TogglePasswordCommand = new Command(() => IsPasswordVisible = !IsPasswordVisible);
            GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));
        }

        #endregion

        #region Login Logic

        private async Task LoginAsync()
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

            bool isAuthenticated = DataRepo.CheckUserAuth(UserName, Password);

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