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
    /// Interaction logic for UserControlSuases.xaml
    /// </summary>
    public partial class UserControlSuases : UserControl
    {
        public TblSauces CurrenSuase;
        public UserControlSuases()
        {
            InitializeComponent();
        }
        public UserControlSuases(TblSauces sauces) : this()
        {
            this.DataContext = sauces;
            CurrenSuase = sauces;

        }
        public event EventHandler add;
        public event EventHandler remove;

        private void chk2_Checked(object sender, RoutedEventArgs e)
        {
            if (add != null)
            {
                add(this, null);
            }

        }

        private void chk2_Unchecked(object sender, RoutedEventArgs e)
        {
            if (remove != null)
            {
                remove(this, null);
            }
        }
    }
}
