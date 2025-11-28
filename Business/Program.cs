using DBInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Start Server
            Console.WriteLine("Welcome to Business server");

            // Bind Interface, create host
            ServiceHost host;
            NetTcpBinding tcp = new NetTcpBinding();
            host = new ServiceHost(typeof(BusinessServer));
            host.AddServiceEndpoint(typeof(BusinessServerInterface), tcp, "net.tcp://0.0.0.0:8101/BusinessService");
            host.Open();

            Console.WriteLine("Business System online");
            Console.ReadLine();
            host.Close();
        }
    }
}
