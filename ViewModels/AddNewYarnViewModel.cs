using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Graphics;
using Mika2027.Models;
using Mika2027.Services;

namespace Mika2027.ViewModels
{
    public partial class AddNewYarnViewModel : ViewModelBase
    {
        #region Backing Fields

        private string id = "";
        private string name = "";
        private string brand = "";
        private string weight = "0";
        private string grams = "";
        private string meters = "";
        private string skeins = "1";
        private string colorLot = "";
        private string image = "";
        private bool isNaturalFibers;
        private bool isMachineWashable;
        private bool isVarigated;

        private string errorGeneral = "";
        private string errorName = "";
        private string errorWeight = "";
        private string errorGrams = "";
        private string errorMeters = "";
        private string errorSkeins = "";
        private string errorMaterials = "";
        private string errorColors = "";

        private bool isEditMode;

        private ColorOption selectedColorOption;
        private string selectedFiberOption;
        private string newFiberPercent = "";

        #endregion

        #region Collections

        public ObservableCollection<Material> Materials { get; } = new ObservableCollection<Material>();
        public ObservableCollection<string> Colors { get; } = new ObservableCollection<string>();

        public ObservableCollection<string> ColorOptions { get; } = new ObservableCollection<string>()
        {
            "Red", "Orange", "Yellow", "Green", "Teal", "Blue", "Purple", "Pink", "Burgundy", "Brown",
            "Baige", "Gray", "Black", "White"
        };

        public ObservableCollection<string> FiberOptions { get; } = new ObservableCollection<string>()
        {
            "Merino Wool", "Wool", "Cotton", "Acrylic", "Polyester",
            "Alpaca", "Mohair", "Silk", "Linen", "Nylon", "Bamboo", "Cashmere"
        };

        #endregion

        #region Getters & Setters

        public string Id
        {
            get => id;
            set
            {
                if (id == value) return;
                id = value;
                OnPropertyChanged();
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (name == value) return;
                name = value;
                OnPropertyChanged();
            }
        }

        public string Brand
        {
            get => brand;
            set
            {
                if (brand == value) return;
                brand = value;
                OnPropertyChanged();
            }
        }

        public string Weight
        {
            get => weight;
            set
            {
                if (weight == value) return;
                weight = value;
                OnPropertyChanged();
            }
        }

        public string Grams
        {
            get => grams;
            set
            {
                if (grams == value) return;
                grams = value;
                OnPropertyChanged();
            }
        }

        public string Meters
        {
            get => meters;
            set
            {
                if (meters == value) return;
                meters = value;
                OnPropertyChanged();
            }
        }

        public string Skeins
        {
            get => skeins;
            set
            {
                if (skeins == value) return;
                skeins = value;
                OnPropertyChanged();
            }
        }

        public string ColorLot
        {
            get => colorLot;
            set
            {
                if (colorLot == value) return;
                colorLot = value;
                OnPropertyChanged();
            }
        }

        public string Image
        {
            get => image;
            set
            {
                if (image == value) return;
                image = value;
                OnPropertyChanged();
            }
        }

        public bool IsNaturalFibers
        {
            get => isNaturalFibers;
            set
            {
                if (isNaturalFibers == value) return;
                isNaturalFibers = value;
                OnPropertyChanged();
            }
        }

        public bool IsMachineWashable
        {
            get => isMachineWashable;
            set
            {
                if (isMachineWashable == value) return;
                isMachineWashable = value;
                OnPropertyChanged();
            }
        }

        public bool IsVarigated
        {
            get => isVarigated;
            set
            {
                if (isVarigated == value) return;
                isVarigated = value;
                OnPropertyChanged();
            }
        }

        public ColorOption SelectedColorOption
        {
            get => selectedColorOption;
            set
            {
                if (selectedColorOption == value) return;
                selectedColorOption = value;
                OnPropertyChanged();
            }
        }

        public string SelectedFiberOption
        {
            get => selectedFiberOption;
            set
            {
                if (selectedFiberOption == value) return;
                selectedFiberOption = value;
                OnPropertyChanged();
            }
        }

        public string NewFiberPercent
        {
            get => newFiberPercent;
            set
            {
                if (newFiberPercent == value) return;
                newFiberPercent = value;
                OnPropertyChanged();
            }
        }

        public bool IsEditMode
        {
            get => isEditMode;
            set
            {
                if (isEditMode == value) return;
                isEditMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PageTitle));
                OnPropertyChanged(nameof(SaveButtonText));
            }
        }

        public string PageTitle
        {
            get
            {
                if (IsEditMode)
                {
                    return "Edit Yarn";
                }
                else
                {
                    return "Add New Yarn";
                }
            }
        }

        public string SaveButtonText
        {
            get
            {
                if (IsEditMode)
                {
                    return "Save Changes";
                }
                else
                {
                    return "Add Yarn";
                }
            }
        }

        public string ErrorGeneral
        {
            get => errorGeneral;
            set
            {
                if (errorGeneral == value) return;
                errorGeneral = value;
                OnPropertyChanged();
            }
        }

        public string ErrorName
        {
            get => errorName;
            set
            {
                if (errorName == value) return;
                errorName = value;
                OnPropertyChanged();
            }
        }

        public string ErrorWeight
        {
            get => errorWeight;
            set
            {
                if (errorWeight == value) return;
                errorWeight = value;
                OnPropertyChanged();
            }
        }

        public string ErrorGrams
        {
            get => errorGrams;
            set
            {
                if (errorGrams == value) return;
                errorGrams = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMeters
        {
            get => errorMeters;
            set
            {
                if (errorMeters == value) return;
                errorMeters = value;
                OnPropertyChanged();
            }
        }

        public string ErrorSkeins
        {
            get => errorSkeins;
            set
            {
                if (errorSkeins == value) return;
                errorSkeins = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMaterials
        {
            get => errorMaterials;
            set
            {
                if (errorMaterials == value) return;
                errorMaterials = value;
                OnPropertyChanged();
            }
        }

        public string ErrorColors
        {
            get => errorColors;
            set
            {
                if (errorColors == value) return;
                errorColors = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Commands

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AddMaterialCommand { get; }
        public ICommand RemoveMaterialCommand { get; }
        public ICommand AddColorCommand { get; }
        public ICommand RemoveColorCommand { get; }
        public ICommand IncreaseSkeinsCommand { get; }
        public ICommand DecreaseSkeinsCommand { get; }
        public ICommand IncreaseWeightCommand { get; }
        public ICommand DecreaseWeightCommand { get; }
        public ICommand ClearCommand { get; }

        #endregion

        #region Constructor

        public AddNewYarnViewModel()
        {
            SaveCommand = new Command(async () => await SaveYarn());
            AddMaterialCommand = new Command(AddMaterial);
            RemoveMaterialCommand = new Command<Material>(RemoveMaterial);
            AddColorCommand = new Command(AddColor);
            RemoveColorCommand = new Command<string>(RemoveColor);
            ClearCommand = new Command(ClearForm);

            CancelCommand = new Command(async () =>
            {
                ClearForm();
                await Shell.Current.GoToAsync("//NewInventoryPage");
            });

            IncreaseSkeinsCommand = new Command(() =>
            {
                int currentValue = 0;
                bool parsed = int.TryParse(Skeins, out currentValue);

                if (parsed)
                {
                    Skeins = (currentValue + 1).ToString();
                }
                else
                {
                    Skeins = "1";
                }
            });

            DecreaseSkeinsCommand = new Command(() =>
            {
                int currentValue = 0;
                bool parsed = int.TryParse(Skeins, out currentValue);

                if (parsed && currentValue > 1)
                {
                    Skeins = (currentValue - 1).ToString();
                }
            });

            IncreaseWeightCommand = new Command(() =>
            {
                int currentValue = 0;
                bool parsed = int.TryParse(Weight, out currentValue);

                if (parsed && currentValue < 8)
                {
                    Weight = (currentValue + 1).ToString();
                }
                else if (parsed == false)
                {
                    Weight = "0";
                }
            });

            DecreaseWeightCommand = new Command(() =>
            {
                int currentValue = 0;
                bool parsed = int.TryParse(Weight, out currentValue);

                if (parsed && currentValue > 0)
                {
                    Weight = (currentValue - 1).ToString();
                }
            });
        }

        #endregion

        #region Load for Edit

        public void LoadYarn(Yarn yarn)
        {
            if (yarn == null)
            {
                return;
            }

            IsEditMode = true;
            Id = yarn.Id;
            Name = yarn.Name;
            Brand = yarn.Brand;
            Weight = yarn.Weight.ToString();
            Grams = yarn.Grams.ToString();
            Meters = yarn.Meters.ToString();
            Skeins = yarn.Skeins.ToString();
            ColorLot = yarn.ColorLot;
            Image = yarn.Image;
            IsNaturalFibers = yarn.IsNaturalFibers;
            IsMachineWashable = yarn.IsMachineWashable;
            IsVarigated = yarn.IsVarigated;

            Materials.Clear();

            foreach (Material material in yarn.Materials)
            {
                Materials.Add(material);
            }

            Colors.Clear();

            foreach (string color in yarn.Colors)
            {
                Colors.Add(color);
            }
        }

        private void ClearForm()
        {
            Name = "";
            Brand = "";
            Weight = "0";
            Grams = "";
            Meters = "";
            Skeins = "1";
            ColorLot = "";
            Image = "";

            IsNaturalFibers = false;
            IsMachineWashable = false;
            IsVarigated = false;

            Materials.Clear();
            Colors.Clear();

            SelectedColorOption = null;
            SelectedFiberOption = null;
            NewFiberPercent = "";

            ErrorGeneral = "";
            ErrorName = "";
            ErrorWeight = "";
            ErrorGrams = "";
            ErrorMeters = "";
            ErrorSkeins = "";
            ErrorMaterials = "";
            ErrorColors = "";

            if (IsEditMode)
            {
                IsEditMode = false;
                Id = "";
            }
        }

        #endregion

        #region Methods

        private void AddMaterial()
        {
            ErrorMaterials = "";

            if (string.IsNullOrWhiteSpace(SelectedFiberOption))
            {
                ErrorMaterials = "Please select a fiber";
                return;
            }

            if (string.IsNullOrWhiteSpace(NewFiberPercent))
            {
                ErrorMaterials = "Please enter a percentage for this fiber";
                return;
            }

            int percent = 0;
            bool parsed = int.TryParse(NewFiberPercent, out percent);

            if (parsed == false || percent <= 0 || percent > 100)
            {
                ErrorMaterials = "Percent must be a number between 1 and 100";
                return;
            }

            bool alreadyExists = false;

            foreach (Material existingMaterial in Materials)
            {
                if (existingMaterial.FiberName == SelectedFiberOption)
                {
                    alreadyExists = true;
                    break;
                }
            }

            if (alreadyExists)
            {
                ErrorMaterials = "This fiber is already added";
                return;
            }

            Material newMaterial = new Material();
            newMaterial.FiberName = SelectedFiberOption;
            newMaterial.Percent = percent;

            Materials.Add(newMaterial);

            SelectedFiberOption = null;
            NewFiberPercent = "";
        }

        private void RemoveMaterial(Material material)
        {
            if (material == null)
            {
                return;
            }

            Materials.Remove(material);
        }

        private void AddColor()
        {
            ErrorColors = "";

            if (SelectedColorOption == null)
            {
                return;
            }

            string colorName = SelectedColorOption.Name;

            if (Colors.Contains(colorName) == false)
            {
                Colors.Add(colorName);
            }

            SelectedColorOption = null;

            if (Colors.Count > 1)
            {
                IsVarigated = true;
            }
        }

        private void RemoveColor(string color)
        {
            if (color == null)
            {
                return;
            }

            Colors.Remove(color);

            if (Colors.Count <= 1)
            {
                IsVarigated = false;
            }
        }

        private async Task SaveYarn()
        {
            ErrorGeneral = "";
            ErrorName = "";
            ErrorWeight = "";
            ErrorGrams = "";
            ErrorMeters = "";
            ErrorSkeins = "";
            ErrorMaterials = "";
            ErrorColors = "";

            bool hasError = false;

            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorName = "Please enter a yarn name";
                hasError = true;
            }

            int weightValue = 0;
            bool weightParsed = false;

            if (string.IsNullOrWhiteSpace(Weight))
            {
                ErrorWeight = "Please enter a weight (number)";
                hasError = true;
            }
            else
            {
                weightParsed = int.TryParse(Weight, out weightValue);

                if (weightParsed == false || weightValue < 0 || weightValue > 8)
                {
                    ErrorWeight = "Weight must be a number between 0 and 8";
                    hasError = true;
                }
            }

            double gramsValue = 0;
            bool gramsParsed = false;

            if (string.IsNullOrWhiteSpace(Grams))
            {
                ErrorGrams = "Please enter grams";
                hasError = true;
            }
            else
            {
                gramsParsed = double.TryParse(Grams, out gramsValue);

                if (gramsParsed == false || gramsValue < 0)
                {
                    ErrorGrams = "Grams must be a valid positive number";
                    hasError = true;
                }
            }

            double metersValue = 0;
            bool metersParsed = false;

            if (string.IsNullOrWhiteSpace(Meters))
            {
                ErrorMeters = "Please enter meters";
                hasError = true;
            }
            else
            {
                metersParsed = double.TryParse(Meters, out metersValue);

                if (metersParsed == false || metersValue < 0)
                {
                    ErrorMeters = "Meters must be a valid positive number";
                    hasError = true;
                }
            }

            int skeinsValue = 0;
            bool skeinsParsed = false;

            if (string.IsNullOrWhiteSpace(Skeins))
            {
                ErrorSkeins = "Please enter number of skeins";
                hasError = true;
            }
            else
            {
                skeinsParsed = int.TryParse(Skeins, out skeinsValue);

                if (skeinsParsed == false || skeinsValue < 0)
                {
                    ErrorSkeins = "Skeins must be a valid positive number";
                    hasError = true;
                }
            }

            if (Materials.Count == 0)
            {
                ErrorMaterials = "Please add at least one material";
                hasError = true;
            }
            else
            {
                int totalPercent = 0;

                foreach (Material material in Materials)
                {
                    totalPercent = totalPercent + material.Percent;
                }

                if (totalPercent != 100)
                {
                    ErrorMaterials = "Total material percentages must equal 100% (currently " + totalPercent.ToString() + "%)";
                    hasError = true;
                }
            }

            if (Colors.Count == 0)
            {
                ErrorColors = "Please add at least one color";
                hasError = true;
            }

            if (hasError)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(Brand))
            {
                Brand = "";
            }
            else
            {
                Brand = Brand.Trim();
            }

            if (string.IsNullOrWhiteSpace(ColorLot))
            {
                ColorLot = "";
            }
            else
            {
                ColorLot = ColorLot.Trim();
            }

            string yarnId = "";

            if (string.IsNullOrWhiteSpace(Id))
            {
                yarnId = Guid.NewGuid().ToString();
            }
            else
            {
                yarnId = Id;
            }

            Yarn yarn = new Yarn();
            yarn.Id = yarnId;
            yarn.Name = Name.Trim();
            yarn.Brand = Brand;
            yarn.ColorLot = ColorLot;
            yarn.Weight = weightValue;
            yarn.Grams = gramsValue;
            yarn.Meters = metersValue;
            yarn.Skeins = skeinsValue;
            yarn.Image = Image;
            yarn.IsNaturalFibers = IsNaturalFibers;
            yarn.IsMachineWashable = IsMachineWashable;
            yarn.IsVarigated = IsVarigated;
            yarn.Materials = new List<Material>(Materials);
            yarn.Colors = new List<string>(Colors);

            try
            {
                bool success = false;

                if (IsEditMode)
                {
                    success = await DataRepo.Instance.UpdateYarn(yarn);
                }
                else
                {
                    success = await DataRepo.Instance.AddYarn(yarn);
                }

                if (success == false)
                {
                    if (IsEditMode)
                    {
                        ErrorGeneral = "Could not update the yarn. Name may already exist.";
                    }
                    else
                    {
                        ErrorGeneral = "Could not add the yarn. Name may already exist.";
                    }

                    return;
                }

                await Shell.Current.GoToAsync("//NewInventoryPage");

                ClearForm();
            }
            catch (Exception ex)
            {
                ErrorGeneral = "Unexpected error: " + ex.Message;

                ClearForm();
                ErrorGeneral = "Unexpected error: " + ex.Message;
            }
        }

        #endregion
    }
} 