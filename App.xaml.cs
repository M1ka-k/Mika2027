using Microsoft.Extensions.DependencyInjection;
using Mika2027.Services;

namespace Mika2027
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            //DataRepo.Instance.LoadYarnFakeData();
            //DataRepo.Instance.LoadUserFakeData();

        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}