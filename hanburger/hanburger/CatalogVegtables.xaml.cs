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
    /// Interaction logic for CatalogVegtables.xaml
    /// </summary>
    public partial class CatalogVegtables : Page
    {

        public CatalogVegtables()
        {
            InitializeComponent();
            List<TblVegetables> VegetablesList = Global.proxy.GetTblVegetables();


            foreach (TblVegetables Vegetables in VegetablesList)
            {


                // יצירת פקד מסוג יוסרקונטרול, שולחים אליו מוצר
                UserControlVegetables us = new UserControlVegetables(Vegetables);
                us.Margin = new Thickness(10);
                us.add += Us_add;
                us.remove += Us_remove;
                gr.Children.Add(us);
            }
        }

        private void Us_remove(object sender, EventArgs e)
        {
            //Global.MyOrderList = null;
            Global.MyOrderList.Remove(((UserControlVegetables)sender).CurrenVegetables);
        }
        TblVegetables vegetables;
        private void Us_add(object sender, EventArgs e)
        {
          
            
                //Global.MyVegatblesList  = new List<TblVegetables> ();
                Global.MyOrderList.Add(((UserControlVegetables)sender).CurrenVegetables);
                //}
                //else
                //{
                //    //בחר אחד בלבד
                //    ((UserControlVegetables)sender).chk1.IsChecked = false;

                //}
            

            //private void Us_MouseDoubleClick(object sender, MouseButtonEventArgs e)
            //{
            //    //TblVegetables VVegetables = new TblVegetables();
            //    //VVegetables = (TblVegetables)sender;
            //    //Global.MyVegatblesList.Add(VVegetables);
            //}


        }
        //מעבר בלחיצת כפתור מקטלוג ירקות לרטבים
        private void bn1_Click(object sender, RoutedEventArgs e)
        {
            NavigationService na = NavigationService.GetNavigationService(this);
            na.Navigate(new CatalogSauses());
        }
    }
}
   
