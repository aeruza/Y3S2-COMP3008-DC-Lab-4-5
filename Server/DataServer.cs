using DBInterface;
using DBLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, UseSynchronizationContext = false)]
    internal class DataServer : DataServerInterface
    {
        private DatabaseClass db = DatabaseClass.Instance;

        public int GetNumEntries()
        {
            return db.GetNumRecords();
        }

        public void GetValuesForEntry(int index, out uint acctNo, out uint pin, out int bal, out string fName, out string lName, out Bitmap image)
        {
            if (index < 0 || index >= db.GetNumRecords())
            {
                Console.WriteLine("Bad index");

                IndexOutOfRangeFault fault = new IndexOutOfRangeFault();
                fault.Issue = "Bad index (" + index + ") inputted";
                throw new FaultException<IndexOutOfRangeFault>(fault, new FaultReason("Invalid index inputted: " + index));
            }

            // No need to try / catch because we're manually checking index bounds before we access the List
            acctNo = db.GetAcctNoByIndex(index);
            pin = db.GetPINByIndex(index);
            bal = db.GetBalanceByIndex(index);
            fName = db.GetFirstNameByIndex(index);
            lName = db.GetLastNameByIndex(index);
            image = new Bitmap(db.GetImageByIndex(index));
        }
    }
}
