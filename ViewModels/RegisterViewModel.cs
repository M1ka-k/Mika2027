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

        private string fullName = "";
        private string email = "";
        private string password1 = "";
        private string password2 = "";
        private bool isPasswordVisible;
        private string errorGeneral = "";
        private string errorFullName = "";
        private string errorEmail = "";
        private string errorPass = "";
        private string errorConfirm = "";

        #endregion

        #region Getters & Setters

        public string FullName
        {
            get => fullName;
            set { 
                if (fullName == value)
                    return;
                fullName = value;
                OnPropertyChanged();
            }
        }

        public string Email
        {
            get => email;
            set { if (email == value)
                    return;
                email = value;
                OnPropertyChanged();
            }
        }

        public string Password1
        {
            get => password1;
            set { 
                if (password1 == value)
                    return; 
                password1 = value;
                OnPropertyChanged(); 
            }
        }

        public string Password2
        {
            get => password2;
            set { 
                if (password2 == value)
                    return; 
                password2 = value;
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
            set { if (errorGeneral == value) return; errorGeneral = value; OnPropertyChanged(); }
        }

        public string ErrorFullName
        {
            get => errorFullName;
            set { 
                if (errorFullName == value)
                    return;
                errorFullName = value;
                OnPropertyChanged(); 
            }
        }

        public string ErrorEmail
        {
            get => errorEmail;
            set { 
                if (errorEmail == value)
                    return;
                errorEmail = value; 
                OnPropertyChanged();
            }
        }

        public string ErrorPass
        {
            get => errorPass;
            set { 
                if (errorPass == value)
                    return; 
                errorPass = value;
                OnPropertyChanged(); 
            }
        }

        public string ErrorConfirm
        {
            get => errorConfirm;
            set { 
                if (errorConfirm == value)
                    return;
                errorConfirm = value;
                OnPropertyChanged();
            }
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

        #region Methods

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
                bool isEmailExsits = await DataRepo.Instance.CheckEmailExists(Email);

                if (isEmailExsits)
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

            await DataRepo.Instance.AddUser(Email, Password1, FullName);
            await Shell.Current.GoToAsync("//MainPage");
        }

        #endregion
    }
}