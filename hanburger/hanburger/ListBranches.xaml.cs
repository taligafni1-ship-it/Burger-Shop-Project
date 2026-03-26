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
    /// Interaction logic for ListBranches.xaml
    /// </summary>
    public partial class ListBranches : Page
    {
        ServiceReference1.ServiceClient proxy;
        public ListBranches()
        {
            proxy = new ServiceReference1.ServiceClient();
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            lstView.ItemsSource = await proxy.GetTblBranchesAsync();
        }
    }
}
