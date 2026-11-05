using System.Text.RegularExpressions;
using System.Windows.Input;
using Mika2027.Helper;
using Mika2027.Models;
using Mika2027.Services;

namespace Mika2027.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        #region Constants

        private const string EmailPattern = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
        private const string PassPattern = @"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{8,}$";

        #endregion

        #region Backing Fields

        private string _fullName = "";
        private string _email = "";
        private string _password1 = "";
        private string _password2 = "";
        private bool _isPasswordVisible;
        private string _errorGeneral = "";
        private string _errorFullName = "";
        private string _errorEmail = "";
        private string _errorPass = "";
        private string _errorConfirm = "";
        private bool _isBusy;

        #endregion

        #region Getters & Setters

        public string FullName
        {
            get => _fullName;
            set { if (_fullName == value) return; _fullName = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { if (_email == value) return; _email = value; OnPropertyChanged(); }
        }

        public string Password1
        {
            get => _password1;
            set { if (_password1 == value) return; _password1 = value; OnPropertyChanged(); }
        }

        public string Password2
        {
            get => _password2;
            set { if (_password2 == value) return; _password2 = value; OnPropertyChanged(); }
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

        public string PasswordIcon => IsPasswordVisible
            ? IconFont.Visibility
            : IconFont.Visibility_off;

        public string ErrorGeneral
        {
            get => _errorGeneral;
            set { if (_errorGeneral == value) return; _errorGeneral = value; OnPropertyChanged(); }
        }

        public string ErrorFullName
        {
            get => _errorFullName;
            set { if (_errorFullName == value) return; _errorFullName = value; OnPropertyChanged(); }
        }

        public string ErrorEmail
        {
            get => _errorEmail;
            set { if (_errorEmail == value) return; _errorEmail = value; OnPropertyChanged(); }
        }

        public string ErrorPass
        {
            get => _errorPass;
            set { if (_errorPass == value) return; _errorPass = value; OnPropertyChanged(); }
        }

        public string ErrorConfirm
        {
            get => _errorConfirm;
            set { if (_errorConfirm == value) return; _errorConfirm = value; OnPropertyChanged(); }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { if (_isBusy == value) return; _isBusy = value; OnPropertyChanged(); }
        }

        #endregion

        #region Commands

        public ICommand RegisterCommand { get; }
        public ICommand TogglePasswordCommand { get; }
        public ICommand GoToLoginCommand { get; }

        #endregion

        #region Constructor

        public RegisterViewModel()
        {
            RegisterCommand = new Command(async () => await RegisterAsync());
            TogglePasswordCommand = new Command(() => IsPasswordVisible = !IsPasswordVisible);
            GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));
        }

        #endregion

        #region Register Logic

        private async Task RegisterAsync()
        {
            ErrorGeneral = "";
            ErrorFullName = "";
            ErrorEmail = "";
            ErrorPass = "";
            ErrorConfirm = "";

            bool isValid = true;

            if (string.IsNullOrEmpty(FullName))
            {
                ErrorFullName = "Please enter your full name";
                isValid = false;
            }

            if (string.IsNullOrEmpty(Email))
            {
                ErrorEmail = "Please enter your email";
                isValid = false;
            }
            else if (!Regex.IsMatch(Email, EmailPattern))
            {
                ErrorEmail = "Incorrect email format";
                isValid = false;
            }
            else
            {
                var user = DataRepo.users.Find(u =>
                    u.Email.Equals(Email, StringComparison.OrdinalIgnoreCase));

                if (user != null)
                {
                    ErrorEmail = "Email already exists";
                    isValid = false;
                }
            }

            if (string.IsNullOrEmpty(Password1))
            {
                ErrorPass = "Please enter a password";
                isValid = false;
            }
            else if (!Regex.IsMatch(Password1, PassPattern))
            {
                ErrorPass = "Password must contain at least 8 characters, uppercase, lowercase and number";
                isValid = false;
            }

            if (string.IsNullOrEmpty(Password2))
            {
                ErrorConfirm = "Please confirm your password";
                isValid = false;
            }
            else if (Password1 != Password2)
            {
                ErrorConfirm = "Passwords are not the same";
                isValid = false;
            }

            if (!isValid)
                return;

            User newUser = new User
            {
                FullName = FullName,
                Email = Email,
                Password = Password1
            };

            DataRepo.users.Add(newUser);
            await Shell.Current.GoToAsync("//MainPage");
        }

        #endregion
    }
}