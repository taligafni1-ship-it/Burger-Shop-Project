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
    /// Interaction logic for List.xaml
    /// </summary>
    public partial class List : UserControl
    {
        public List(BaseEntity item)
        {
            
            InitializeComponent();
         
                if (item is TblSauces)
                {
                    txtName.Text = ((TblSauces)item ).SauceName;
                }
                if (item is TblBreads)
                {
                    txtName.Text = ((TblBreads)item).BreadName;
                }
                if (item is TblHamburger)
                {
                    txtName.Text = ((TblHamburger)item).HamburgerName;
                }
                if (item is TblVegetables)
                {
                    txtName.Text = ((TblVegetables)item).VegetablesName;
                }
                if (item is TblExtras)
                {
                    txtName.Text = ((TblExtras)item).ExtraName;
                }
                if (item is TblBranches)
                {
                    txtName.Text = ((TblBranches)item).BranchAddress;
                }



            
                if (true)
            {

            }
        }
    }
}
