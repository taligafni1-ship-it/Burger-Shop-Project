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
    /// Interaction logic for manager.xaml
    /// </summary>
    public partial class manager : Page 
    {
        ServiceClient proxy;
        TblCustomers customers;
        TblManegers manegers;
        public manager()
        {
            proxy = new ServiceClient();
            InitializeComponent();
        }

        private async void btn1_Click(object sender, RoutedEventArgs e)
        {
       Global .CurrentManegers  = await proxy.LoginManegersByCodeAsync(txtN.Text);

            if (Global.CurrentManegers == null)
            {

                txtMsg.Text = "נסה שנית ";
            }
            else
            {
                //txtMsg.Text = manegers.ManegerName + "" + "ברוכים הבאים";
               
                    NavigationService na = NavigationService.GetNavigationService(this);
                    na.Navigate(new Page1());
               
            }
        }
        
    }
}
