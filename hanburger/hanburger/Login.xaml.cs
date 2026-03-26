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
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Page
    {
       ServiceClient proxy;
       TblCustomers customers;
   
        public Login()
        {
            proxy = new ServiceClient();
            InitializeComponent();
            
        }

        private async void btn1_Click(object sender, RoutedEventArgs e)
        {
            //חיפוש לקוח והרשמה
            Global .CurrentCustomers  = await proxy.LoginCustomerByCodePassAsync(txtN.Text, txtP.Text);
           
            if (Global.CurrentCustomers == null)
            {

                txtMsg.Text = "נסה שנית או הרשם";
            }
            else
            {
                txtMsg.Text = Global.CurrentCustomers.FirstName + " " + Global.CurrentCustomers.LastName + "" + "ברוכים הבאים";

            }
        }

      
        //יצירת לקוח חדש
        private async void btn11_Click_1(object sender, RoutedEventArgs e)
        {
          
            Global .CurrentCustomers .Phone = txtP1.Text;
            Global.CurrentCustomers.CustomerId = txtN1.Text;
            Global.CurrentCustomers.FirstName = txtFName15.Text;
            Global.CurrentCustomers.LastName = txtLName1.Text;
            Global.CurrentCustomers.Address = txtTelefon156.Text;
            Global.CurrentCustomers.City = (TblCities)cmbCity.SelectedItem;
            await proxy.AddCustomersAsync(Global.CurrentCustomers);
            gggggg.Visibility = Visibility.Visible;

        }

        //קומבו בוקס לבחירת עיר
        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            cmbCity.ItemsSource = await proxy.GetCitiesAsync();
        }

        private void cmbCity_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
