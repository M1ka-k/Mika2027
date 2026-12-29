using Mika2027.Models;
using Mika2027.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Mika2027.ViewModels
{
    public class NewInventoryViewModel : ViewModelBase
    {
        private ObservableCollection<Yarn> yarns;

        public ObservableCollection<Yarn> Yarns
        {
            get => yarns;
            set
            {
                if (yarns == value) 
                    return;
                yarns = value;
                OnPropertyChanged();
            }
        }
        #region Constructor
        public NewInventoryViewModel()
        {
            Yarns = new ObservableCollection<Yarn>(DataRepo.Instance.yarns);
            GoToAddNewYarnPageCommand = new Command(async () => await Shell.Current.GoToAsync("//AddNewYarnPage"));
        }
        #endregion
        #region Meathods
        public ICommand GoToAddNewYarnPageCommand { get; }
        public void Refresh()
        {
            Yarns = new ObservableCollection<Yarn>(DataRepo.Instance.yarns);
        }
        #endregion
    }
}