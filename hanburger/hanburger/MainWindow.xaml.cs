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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ServiceClient proxy;
        public MainWindow()
        {
            InitializeComponent();
            
        }

       //לעבור בין עמוד לעמוד בלחיצת כפתור
        private void HamburgerMenuItem_Selected_1(object sender, RoutedEventArgs e)
        {
            frm1.Navigate(new usingControlBreadsKatalog());
        }

        private void HamburgerMenuItem_Selected(object sender, RoutedEventArgs e)
        {
            frm1.Navigate(new CatalogVegtables());
        }

        private void HamburgerMenuItem_Selected_2(object sender, RoutedEventArgs e)
        {
            frm1.Navigate(new CatalogSauses());
        }


        private void HamburgerMenuItem_Selected_3(object sender, RoutedEventArgs e)
        {
            frm1.Navigate(new CatalogExtas());
        }
        private void HamburgerMenuItem_Selected_4(object sender, RoutedEventArgs e)
        {
            frm1.Navigate(new usingControlBreadsKatalog());
        }

        private void HamburgerMenuItem_Selected_5(object sender, RoutedEventArgs e)
        {
            frm1.Navigate(new Login());
        }
        TblOrders orders;
        //אם לקוח אינו רשום הוא עובר להרשמה ואם הוא שמור אז זה שומר את הזמנתו
        private void btn1_Click(object sender, RoutedEventArgs e)
        {

            txtham.Visibility = Visibility.Collapsed;
            if (Global.CurrentCustomers.CustomerId == null)
                frm1.Navigate(new Login());
            else
            {
                Global.CurrentOrders = new TblOrders();
                Global.CurrentOrders.Cashier = Global.CurrentCustomers;
                Global.CurrentOrders.OrderDate = DateTime.Today;
                Global.CurrentOrders.OrderHour = DateTime.Now;
                //  Global.CurrentOrders.OrderMumber =;
                //Global.CurrentOrders.WayPay =;

            Global .CurrentOrders =  Global.proxy.AddTblOrders(Global.CurrentOrders);
            TblOrderDetails orderDetails= new TblOrderDetails();
                orderDetails.HamburgerCode = Global.MyHamburger;
                orderDetails.BreadCode = Global.MyBreads;
                orderDetails.OrderNumber = Global.CurrentOrders;
              orderDetails =  Global.proxy.AddTblOrderDetails(orderDetails);

                foreach (BaseEntity entity in Global.MyOrderList)
                {
                    if (entity is TblVegetables)
                    {
                        TblDetailOrderVegetable vegetable = new TblDetailOrderVegetable();
                        vegetable.VegetableCode = (TblVegetables)entity;
                        vegetable.OrderDetailCode = orderDetails.OrderDetailCode;
                      Global.proxy.AddDetailOrderVegetable(vegetable);
                    }
                    if (entity is TblSauces)
                    {
                        TblDetalOrderSauces sauces = new TblDetalOrderSauces();
                        sauces.SaucesCode = (TblSauces)entity;
                        sauces.OrderDetailCode = orderDetails.OrderDetailCode;
                        Global.proxy.AddDetalOrderSauces(sauces);
                       
                    }
                    if (entity is TblExtras)
                    {
                        TblDetailOrderExtras extras = new TblDetailOrderExtras();
                        extras.ExtraCode = (TblExtras)entity;
                        extras.OrderDetailCode = orderDetails.OrderDetailCode;
                        Global.proxy.AddDetailOrderExtras(extras);
                    }
                }
                TblOrderDetails details = new TblOrderDetails();
                details.BreadCode = Global.MyBreads;
                details.HamburgerCode = Global.MyHamburger;
                Global.proxy.AddTblOrderDetails(details);
            }
        }
       
        private void HamburgerMenuItem_Selected_7(object sender, RoutedEventArgs e)
        {
            frm1.Navigate(new CatalogBranch());
        }

        private void btnShow_Click(object sender, RoutedEventArgs e)
        {
            //הוספת הפריטים הבודb לרשימה 
            stk.Children.Clear();
           
            List ei = new List((BaseEntity)Global.MyBreads);
            stk.Children.Add(ei);
            List i = new List((BaseEntity)Global.MyHamburger);
            stk.Children.Add(i);
            foreach (BaseEntity item  in Global.MyOrderList)
            {


                // יצירת פקד מסוג יוסרקונטרול, שולחים אליו מוצר
                List us = new List(item);
                us.Margin = new Thickness(10);
                //us.add += Us_add;
                //us.remove += Us_remove;
                stk.Children.Add(us);
            }
      
           

        }

        private void HamburgerMenuItem_Selected_6(object sender, RoutedEventArgs e)
        {
            frm1.Navigate(new manager());
        }

        private void btnShow2_Click(object sender, RoutedEventArgs e)
        {
            if (Global.myBranch != null)
            {
                stk.Children.Clear();
                List tt = new List((BaseEntity)Global.myBranch);
                stk.Children.Add(tt);
            }
            else
                frm1.Navigate(new CatalogBranch());

        }
    }
}
