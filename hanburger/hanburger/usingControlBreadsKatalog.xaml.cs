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
    /// Interaction logic for usingControlBreadsKatalog.xaml
    /// </summary>
    public partial class usingControlBreadsKatalog : Page
    {
        int numBread;
        public usingControlBreadsKatalog()
        {
            
            InitializeComponent();
            List<TblBreads> BreadsList = Global.proxy.GetBreads();

         
            foreach (TblBreads br in BreadsList)
            {


                // יצירת פקד מסוג יוסרקונטרול, שולחים אליו מוצר
                UserControl1 us = new UserControl1(br);
                us.Margin = new Thickness(10);
                us.add += Us_add;
                us.remove += Us_remove; 
                gr.Children.Add(us);
            }
        }

        private void Us_remove(object sender, EventArgs e)
        {
            Global.MyBreads = null;
        }

        private void Us_add(object sender, EventArgs e)
        {
            if (Global.MyBreads == null)
            {
                Global.MyBreads = new TblBreads();
                Global.MyBreads = ((UserControl1)sender).CurrenBread;
            }
            else
            {
                //בחר אחד בלבד
                ((UserControl1)sender).ck.IsChecked = false;

            }
        }

        //private void Us_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        //{
        //    TblBreads BBreads = new TblBreads();
        //    BBreads = (TblBreads)sender;
        //    Global.MyBreadsList.Add(BBreads);
        //}

        //מעבר בלחיצת כפתור מקטלוג לחמים להמבורגרים
        private void bn1_Click(object sender, RoutedEventArgs e)
        {
            if (Global.MyBreads != null)
            {
                NavigationService na = NavigationService.GetNavigationService(this);
                na.Navigate(new CatalogHamburger());
            }
        }
    }
}
