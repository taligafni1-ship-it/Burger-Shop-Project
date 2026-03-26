using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace hanburger
{
    //public class PersonConverter : IValueConverter
    //{
    //    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        Service.Equipment  usr = value as Service.Equipment;  //type checked
    //        if (usr == null)
    //            return null;
    //        else
    //            return usr.eName + ", " + usr.ePrice;
    //    }

    //    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        return parameter;
    //    }
    //}

    ////https://stackoverflow.com/questions/1317891/simple-wpf-radiobutton-binding
    //public class GenderConverter : IValueConverter
    //{
    //    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        if (value is bool )
    //        {
    //            return (bool)value == bool.Parse(parameter.ToString());
    //        }
    //        else return false;
    //    }

    //    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        return parameter;
    //    }
    //}


    //public class DateConverter : IValueConverter
    //{
    //    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        if (value == null || (DateTime)value == DateTime.MinValue)
    //            return null;
    //        else
    //            return ((DateTime)value).ToString("d", new CultureInfo("en-GB"));
    //    }

    //    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        return parameter;
    //    }
    //}
    public class ImageConverter : IValueConverter
        { 
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
                return MyImage.GetImage(value.ToString());
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

   
}
