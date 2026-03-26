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
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : UserControl
    {
        public TblBreads CurrenBread;
        public UserControl1()
        {
            InitializeComponent();
        }
        public UserControl1(TblBreads Breads) : this()
        {
            this.DataContext = Breads;
            CurrenBread = Breads;
        }
        //צאק בוקס יוזר קונטרול
        public event EventHandler add;
        public event EventHandler remove;


        private void ck_Checked(object sender, RoutedEventArgs e)
        {
            if (add != null)
            {
                add(this, null);
            }
        }

        private void ck_Unchecked(object sender, RoutedEventArgs e)
        {
            if (remove != null)
            {
                remove(this, null);
            }
        }
    }
}
