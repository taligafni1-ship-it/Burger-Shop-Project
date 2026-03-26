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
    /// Interaction logic for CatalogExtas.xaml
    /// </summary>
    public partial class CatalogExtas : Page
    {
        public CatalogExtas()
        {
            InitializeComponent();
            List<TblExtras> ExtrasList = Global.proxy.getExtras();


            foreach (TblExtras extras in ExtrasList)
            {


                // יצירת פקד מסוג יוסרקונטרול, שולחים אליו מוצר
                UserControlEtra us = new UserControlEtra(extras);
                us.Margin = new Thickness(10);
                us.add += Us_add; ;
                us.remove += Us_remove; ;
                gr.Children.Add(us);
            }
        }

        private void Us_remove(object sender, EventArgs e)
        {
            Global.MyOrderList.Remove(((UserControlEtra)sender).CurrenExtras);
        }

        private void Us_add(object sender, EventArgs e)
        {
            Global.MyOrderList.Add(((UserControlEtra)sender).CurrenExtras);
        }

        //    private void Us_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        //{
        //    TblExtras Eextras = new TblExtras();
        //    Eextras = (TblExtras)sender;
        //    Global.myExtrasList.Add(Eextras);
        //}
    }
}
