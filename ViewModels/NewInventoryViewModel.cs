using System.Collections.ObjectModel;
using Mika2027.Models;
using Mika2027.Services;

namespace Mika2027.ViewModels
{
    public class NewInventoryViewModel : ViewModelBase
    {
        private ObservableCollection<Yarn> _yarns;

        public ObservableCollection<Yarn> Yarns
        {
            get => _yarns;
            set
            {
                if (_yarns == value) return;
                _yarns = value;
                OnPropertyChanged();
            }
        }

        public NewInventoryViewModel()
        {
            Yarns = new ObservableCollection<Yarn>(DataRepo.yarns);
        }
        public void Refresh()
        {
            Yarns = new ObservableCollection<Yarn>(DataRepo.yarns);
        }
    }
}