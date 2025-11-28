using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBLibrary
{
    public class DataStruct
    {
        public int index;
        public uint acctNo;
        public uint pin;
        public int balance;
        public string firstName;
        public string lastName;
        public Bitmap image;
        public DataStruct()
        {
            index = -1;
            acctNo = 0;
            pin = 0;
            balance = 0;
            firstName = "";
            lastName = "";
            image = null;
        }

        public DataStruct(int inindex, uint inacctNo, uint inpin, int inbalance, string infirstName, string inlastName, Bitmap inImage)
        {
            index = inindex;
            acctNo = inacctNo;
            pin = inpin;
            balance = inbalance;
            firstName = infirstName;
            lastName = inlastName;
            image = inImage;
        }
    }
}
