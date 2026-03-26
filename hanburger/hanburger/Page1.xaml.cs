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
using hanburger.ServiceReference1;

namespace hanburger
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
       
        TblBranches Branches;
        public Page1()
        {
            InitializeComponent();
            cmbCity.ItemsSource =Global.proxy.GetCities();
        }
      
        private async void btn1_Click(object sender, RoutedEventArgs e)
        {
            Branches = new TblBranches();
            Branches.BranchManager= Global .CurrentManegers.ManegerName;
            Branches.BranchCity =(TblCities ) cmbCity.SelectedItem ;
            Branches.BranchAddress = txt888888.Text;
            Branches.BranchPhone = txt101010.Text;
            Branches.BranchManager = "456788888";
            await Global.proxy.AddBrancheAsync(Branches);
            gggggg.Visibility = Visibility.Visible;
        }
    }
}
