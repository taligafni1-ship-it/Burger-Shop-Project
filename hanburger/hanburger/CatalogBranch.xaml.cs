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
    /// Interaction logic for CatalogBranch.xaml
    /// </summary>
    public partial class CatalogBranch : Page
    {
        public CatalogBranch()
        {
            InitializeComponent();
           List<TblBranches> BranchesList = Global.proxy.GetTblBranches();



            foreach (TblBranches branches in BranchesList)
            {


                // יצירת פקד מסוג יוסרקונטרול, שולחים אליו מוצר
                UserBreanchl2 us = new UserBreanchl2(branches);
                us.Margin = new Thickness(10);

                us.add += Us_add; ;
                us.remove += Us_remove;
                gr.Children.Add(us);
            }
        }

        private void Us_remove(object sender, EventArgs e)
        {
            Global.myBranch = null;
        }

        private void Us_add(object sender, EventArgs e)
        {
            if (Global.myBranch == null)
            {
                Global.myBranch = new TblBranches();
                Global.myBranch = ((UserBreanchl2)sender).CurrenBranch;
            }
            else
            {
                //בחר אחד בלבד
                ((UserBreanchl2)sender).chk5.IsChecked = false;

            }
        }

        private void Us_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            TblBranches Bbranch = new TblBranches();
            Bbranch = (TblBranches)sender;
            Global.MyOrderList.Add(Bbranch);
            
        }

        private void rb2_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void bn1_Click(object sender, RoutedEventArgs e)
        {

            kkkkkk.Visibility = Visibility.Visible;
        }
    }
}
