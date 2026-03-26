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
    /// Interaction logic for UserControlHamburger.xaml
    /// </summary>
    public partial class UserControlHamburger : UserControl
    {
        public TblHamburger CurrenHhamburger;
        public UserControlHamburger()
        {
            InitializeComponent();
        }
        public UserControlHamburger(TblHamburger Hamburger) : this()
        {
            this.DataContext = Hamburger;
            CurrenHhamburger = Hamburger;
        }
        public event EventHandler add; 
        public event EventHandler remove;

        private void rb2_Checked(object sender, RoutedEventArgs e)
        {
            if (add!=null)
            {
                add(this, null);
            }
        }

        private void rb2_Unchecked(object sender, RoutedEventArgs e)
        {
            if (remove  != null)
            {
                remove(this, null);
            }

        }
    }
}
