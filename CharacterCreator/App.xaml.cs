using CharacterCreator.Model;
using CharacterCreator.ViewModel;
using System.Configuration;
using System.Data;
using System.Windows;

namespace CharacterCreator
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private CharacterModel _model;
        private CharacterViewModel _viewmodel;
        private MainWindow _mainWindow;
        public App()
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _model=new CharacterModel(); ;
            _viewmodel=new CharacterViewModel(_model);
            _mainWindow = new MainWindow();
            _mainWindow.DataContext = _viewmodel;
            _mainWindow.Show();
        }
    }

}
