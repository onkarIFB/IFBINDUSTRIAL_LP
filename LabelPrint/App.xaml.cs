using LabelPrint.Data;
using LabelPrint.Data.LabelPrint.Data;
using System.Configuration;
using System.Data;
using System.Windows;

namespace LabelPrint
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var dbFactory = new DbFactory();

            var initializer = new DatabaseInitializer(dbFactory);

            initializer.Initialize();
        }

    }

}
