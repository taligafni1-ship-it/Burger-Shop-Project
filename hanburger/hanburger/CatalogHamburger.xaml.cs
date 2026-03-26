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
    /// Interaction logic for CatalogHamburger.xaml
    /// </summary>
    public partial class CatalogHamburger : Page
    {
     
        public CatalogHamburger()
        {
            InitializeComponent();
            List<TblHamburger> EHamburgerList = Global.proxy.GetHamburger();


            foreach (TblHamburger extras in EHamburgerList)
            {


                // יצירת פקד מסוג יוסרקונטרול, שולחים אליו מוצר
                UserControlHamburger us = new UserControlHamburger(extras);
                us.Margin = new Thickness(10);
             
                us.add += Us_add;
                us.remove += Us_remove;
                gr.Children.Add(us);
            }
        }

        private void Us_remove(object sender, EventArgs e)
        {
            Global .MyHamburger = null;
          //  Global.MyHamburgerList.Remove(((UserControlHamburger)sender).CurrenHhamburger);
        }

    //    TblHamburger Hhamburger;
        private void Us_add(object sender, EventArgs e)
        {
            if (Global.MyHamburger == null)
            {
                Global.MyHamburger = new TblHamburger();
                Global.MyHamburger = ((UserControlHamburger)sender).CurrenHhamburger;
            }
            else
            {
                //בחר אחד בלבד
                ((UserControlHamburger)sender).rb2.IsChecked = false;

            }
           
           
        }

        private void Us_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
          
        }

        //מעבר בלחיצת כפתור מקטלוג המבורגרים לירקות
        private void bn1_Click(object sender, RoutedEventArgs e)
        {
            if (Global.MyHamburger!= null)
            {
                NavigationService na = NavigationService.GetNavigationService(this);
                na.Navigate(new CatalogVegtables());
            }
           
           
        }
    }
}
