using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DBLibrary
{
    public class DatabaseClass
    {
        Random rnd = new Random();
        private readonly List<DataStruct> database;

        public static DatabaseClass Instance { get; } = new DatabaseClass();
        private DatabaseClass()
        {
            database = new List<DataStruct>();
            Generator g = new Generator();
            for (int i = 0; i < 100000; i++)
            {
                g.GetNextAccount(out uint pin, out uint acctNo, out string firstName,
                    out string lastName, out int balance, out Bitmap image);
                database.Add(new DataStruct(i, acctNo, pin, balance, firstName, lastName, image));
            }
        }

        public uint GetAcctNoByIndex(int index)
        {
            return database[index].acctNo;
        }

        public uint GetPINByIndex(int index)
        {
            return database[index].pin;
        }

        public string GetFirstNameByIndex(int index)
        {
            return database[index].firstName;
        }

        public string GetLastNameByIndex(int index)
        {
            return database[index].lastName;
        }

        public int GetBalanceByIndex(int index)
        {
            return database[index].balance;
        }

        public Bitmap GetImageByIndex(int index)
        {
            return database[index].image;
        }

        public int GetNumRecords()
        {
            return database.Count;
        }
    }
}
