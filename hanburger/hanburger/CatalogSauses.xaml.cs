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
    /// Interaction logic for CatalogSauses.xaml
    /// </summary>
    public partial class CatalogSauses : Page
    {

        public CatalogSauses()
        {
            InitializeComponent();
            List<TblSauces> SaucesList = Global.proxy.GetSauces();


            foreach (TblSauces sauces in SaucesList)
            {


                // יצירת פקד מסוג יוסרקונטרול, שולחים אליו מוצר
                UserControlSuases us = new UserControlSuases(sauces);
                us.Margin = new Thickness(10);
                us.add += Us_add;
                us.remove += Us_remove;
                gr.Children.Add(us);
            }
        }

        private void Us_remove(object sender, EventArgs e)
        {
            Global.MyOrderList.Remove(((UserControlEtra)sender).CurrenExtras);
        }

        private void Us_add(object sender, EventArgs e)
        {
            
           
             //   Global.MySaucesList = new MySaucesList();
                Global.MyOrderList.Add(((UserControlSuases)sender).CurrenSuase); 
            
           

        }


        //מעבר בלחיצת כפתור מקטלוג רטבים לתוספות
        //private void bn1_Click(object sender, RoutedEventArgs e)
        //{
        //    NavigationService na = NavigationService.GetNavigationService(this);
        //    na.Navigate(new CatalogExtas());
        //}
    }
}
