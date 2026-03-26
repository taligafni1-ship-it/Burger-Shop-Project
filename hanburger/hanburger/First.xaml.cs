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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace hanburger
{
    /// <summary>
    /// Interaction logic for First.xaml
    /// </summary>
    public partial class First : Page
    {
        public First()
        {
            myFram1.Navigate(new MainWindow());
            InitializeComponent();
        }

        private void btn1_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
