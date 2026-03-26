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
    /// Interaction logic for UserControlVegetables.xaml
    /// </summary>
    public partial class UserControlVegetables : UserControl
    {
        public TblVegetables CurrenVegetables;
        public UserControlVegetables()
        {
            InitializeComponent();
        }
        public UserControlVegetables(TblVegetables vegetables):this()
        {
            this.DataContext = vegetables;
            CurrenVegetables = vegetables;
        }
        //צאק בוקס יוזר קונטרול
        public event EventHandler add;
        public event EventHandler remove;

        private void chk1_Checked(object sender, RoutedEventArgs e)
        {
            if (add != null)
            {
                add(this, null);
            }
        }

        private void chk1_Unchecked(object sender, RoutedEventArgs e)
        {
            if (remove != null)
            {
                remove(this, null);
            }
        }
    }
}
