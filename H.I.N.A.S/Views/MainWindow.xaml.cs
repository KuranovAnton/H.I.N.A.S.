using H.I.N.A.S_.ViewModels;
using H.I.N.A.S_.Views;

using System.Numerics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace H.I.N.A.S_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NavigateToPlaner_Click(object sender, RoutedEventArgs e)
        {
            var planerWindow = new PlanerWindow();
            planerWindow.Show();

            this.Close();
        }
    }
}