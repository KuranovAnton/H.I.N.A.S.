using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using H.I.N.A.S_.ViewModels;

namespace H.I.N.A.S_.Views
{
    /// <summary>
    /// Логика взаимодействия для PlanerWindow.xaml
    /// </summary>
    public partial class PlanerWindow : Window
    {
        public PlanerWindow()
        {
            InitializeComponent();
            DataContext = new PlanerViewModel();
        }

        private void GoToMainWindow_Click(object sender, RoutedEventArgs e)
        {
            // Возврат к главному окну
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
