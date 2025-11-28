using DBInterface;
using DBLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Business
{
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, UseSynchronizationContext = false)]
    public class BusinessServer : BusinessServerInterface
    {

        private DatabaseClass db = DatabaseClass.Instance;
        private uint logNumber = 1;

        public int GetNumEntries()
        {
            // Factory to generate remote connections to remote calls. Hides the RPC stuff
            DataServerInterface foob;
            int entries = -1;
            ChannelFactory<DataServerInterface> foobFactory;
            NetTcpBinding tcp = new NetTcpBinding();
            string URL = "net.tcp://localhost:8100/DataService";
            foobFactory = new ChannelFactory<DataServerInterface>(tcp, URL);
            foob = foobFactory.CreateChannel();

            try
            {
                entries = foob.GetNumEntries();
                Log("[SUCCESS]: GetNumEntries. Number of Entries retrieved: " + entries);

            } catch (Exception e) {
                Log("[WARNING]: GetNumEntries: Failed with exception: " + e.Message);
            }
            return entries;
        }

        public void GetValuesForEntry(int index, out uint acctNo, out uint pin, out int bal, out string fName, out string lName, out Bitmap image)
        {
            DataServerInterface foob;
            ChannelFactory<DataServerInterface> foobFactory;
            NetTcpBinding tcp = new NetTcpBinding();
            string URL = "net.tcp://localhost:8100/DataService";
            foobFactory = new ChannelFactory<DataServerInterface>(tcp, URL);
            foob = foobFactory.CreateChannel();

            if (index < 0 || index >= db.GetNumRecords())
            {
                Console.WriteLine("Bad index");
                Log("[ERROR]: GetValuesForEntry: Failed with index out of bounds: " + index + " | Bounds: 0 - " + GetNumEntries().ToString());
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
            Log("[SUCCESS]: GetValuesForEntry: Values retrieved for inputted index: " + index);
        }

        public void SearchByLastName(string lastName, out int index, out uint acctNo, out uint pin, out int bal, out string fName, out Bitmap image)
        {
            index = -1;
            acctNo = 0;
            pin = 0;
            bal = 0;
            fName = "";
            image = null;

            for (int i = 0; i < db.GetNumRecords(); i++)
            {
                if (db.GetLastNameByIndex(i).Equals(lastName))
                {
                    index = i; // Set the index to the first match found
                    acctNo = db.GetAcctNoByIndex(i);
                    pin = db.GetPINByIndex(i);
                    bal = db.GetBalanceByIndex(i);
                    fName = db.GetFirstNameByIndex(i);
                    image = new Bitmap(db.GetImageByIndex(i));
                    Log("[SUCCESS]: SearchByLastName: Entry found with last name: " + lastName + " at index: " + index);
                    return; // Exit after finding the first match
                }
            }

            // If we reach here, no match was found
            Log("[WARNING]: SearchByLastName: No entry found with last name: " + lastName);
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        private void Log(string logString)
        {
            Console.WriteLine("Task #" + logNumber + ": " + logString);
            logNumber++;
        }
    }
}
