using Microsoft.Extensions.DependencyInjection;

namespace EjercicioDnh6932077
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new MainPage();
        }
    }
}