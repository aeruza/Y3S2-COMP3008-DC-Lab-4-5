using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DBLibrary
{
    internal class Generator
    {
        Random rnd = new Random();
        String[] firstNames = { "Matt", "Dave", "Alice", "John", "Betty", "Jane", "Sally", "Mark", "Kai", "Shan", "Janice", "Kelly" };
        String[] lastNames = { "Jones", "Smith", "Lee", "Chan", "Firs", "Chen", "Prost", "Singh", "Devin", "Tao", "Pinch" };
        List<Bitmap> images = null;
        public Generator()
        {
            images = new List<Bitmap>();

            for (int c = 0; c < 10; c++)
            {

                Bitmap image = new Bitmap(16, 16);

                for (int i = 0; i < 16; i++)
                {
                    for (int j = 0; j < 16; j++)
                    {
                        int r = rnd.Next(0, 256);
                        int g = rnd.Next(0, 256);
                        int b = rnd.Next(0, 256);
                        image.SetPixel(i, j, Color.FromArgb(r, g, b));
                    }
                }
                images.Add(image);
            }

        }
        private string GetFirstname()
        {
            return firstNames[rnd.Next(0, 12)];
        }
        private string GetLastname()
        {
            return lastNames[rnd.Next(0, 11)];
        }
        private uint getPIN()
        {
            return (uint) rnd.Next(9999);
        }
        private uint getAcctNo()
        {
            return (uint) rnd.Next(100000000, 999999999);
        }
        private int getBalance()
        {
            return rnd.Next(-10000, 10000);
        }
        private Bitmap getImage()
        {
            return images[rnd.Next(0, 9)];
        }

        public void GetNextAccount(out uint pin, out uint acctNo, out string firstName, out string lastName, out int balance, out Bitmap image)
        {
            pin = getPIN();
            acctNo = getAcctNo();
            firstName = GetFirstname();
            lastName = GetLastname();
            balance = getBalance();
            image = getImage();
        }
    }
}