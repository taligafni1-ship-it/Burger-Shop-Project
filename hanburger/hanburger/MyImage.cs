using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Win32;
using System.IO;
using hanburger.ServiceReference1;//.Service;
using System.Windows.Media.Imaging;

namespace hanburger
{

    public class MyImage
    {
        public static string UploadImage_Dlg()
        {
            string filename = null;
            // יצירת אוביקט שיודע לפתוח חלון 
            OpenFileDialog dlg = new OpenFileDialog();
            // קביעת מסנן לבחירת קובץ רק סיומות אלו יוכלו להיבחר 
            dlg.Filter = "All Images | *.jpg;*.jpeg;*.tif;*.tiff;*.bmp;*.png|JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif";
            //פותח חלונית בחירת תמונה ומחזיר האם נבחרה תמונה 
            Nullable<bool> result = dlg.ShowDialog();
            if (result == true)
            {
                filename = dlg.FileName;
                filename = SaveImage(filename); //  שמירת התמונה בתיקייה המקומית
            }
            return filename;
        }


        public static string SaveImage(string sourcefileName)
        {
            string fileName = System.IO.Path.GetFileName(sourcefileName);
            string path = Global.GetCurrentPath() + @"MyPictures\" + fileName;

            if (!File.Exists(path))
            {
                byte[] imgArray = File.ReadAllBytes(sourcefileName);
                var stream = new MemoryStream(imgArray);
                System.Drawing.Image img = System.Drawing.Image.FromStream(stream);

                img.Save(path);
            }
            return fileName;
        }

        public static void SendImage(string image)//פעולה שמקבלת שם תמונה ושולחת אותה לשרת
        {
            string path = Global.GetCurrentPath() + @"MyPictures\" + image;
            byte[] imgArray = File.ReadAllBytes(path);//קריאת התמונה מהתיקיה המקומית
            Global.proxy.SaveImage(imgArray, image);//שליחה לפעולה בשרת
        }
        public static BitmapImage GetImage(string fileName)
        {
            if (fileName == null || fileName.ToString() == "")
                return null;
            string localPath = Path.Combine(Environment.CurrentDirectory, @"..\..\" + "/MyPictures/");
            string localFilePath = Path.Combine(localPath, fileName);
            if (!File.Exists(localFilePath))//אם הקובץ לא קיים בתיקייה מקומית
            {
                byte[] imageArr = Global.proxy.GetImage(fileName);//קבלת הקובץ מהשרת
                var stream = new MemoryStream(imageArr);
                System.Drawing.Image image = System.Drawing.Image.FromStream(stream);
                image.Save(localFilePath);//שמירה בתיקיה מקומית
            }
            return new BitmapImage(new Uri(localFilePath));
        }
    }
}
