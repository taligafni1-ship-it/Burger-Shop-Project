using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hanburger.ServiceReference1;
namespace hanburger
{
    public static class Global
    {
        public static ServiceClient proxy = new ServiceClient();

        public static TblManegers CurrentManegers = new TblManegers();
        public static TblCustomers CurrentCustomers = new TblCustomers();
        public static TblOrders CurrentOrders = new TblOrders();
        public static TblBranches myBranch;
        //public static List<TblBranches> MyBranchesList = new List<TblBranches>();
        //public static List<TblExtras>myExtrasList = new List<TblExtras>();
        public static TblHamburger MyHamburger;
        //public static List<TblSauces> MySaucesList = new List<TblSauces>();
        //public static List<TblVegetables> MyVegatblesList = new List<TblVegetables>();
        //public static List<TblBreads> MyBreadsList = new List<TblBreads>();
        public static TblBreads MyBreads;

        public static List<BaseEntity> MyOrderList = new List<BaseEntity>();
        public static string GetCurrentPath()
        {
            string path = System.IO.Directory.GetCurrentDirectory();
            string[] arr = path.Split('\\');
            path = "";
            for (int i = 0; i < arr.Length - 2; i++)
            {
                path += arr[i] + "\\";
            }
            return path;
        }

        //public static string GetCurrentPath()
        //{
        //    string path = System.IO.Directory.GetCurrentDirectory();
        //    string[] arr = path.Split('\\');
        //    path = "";
        //    for (int i = 0; i < arr.Length - 2; i++)
        //    {
        //        path += arr[i] + "\\";
        //    }
        //    return path;
        //}
    }
}
