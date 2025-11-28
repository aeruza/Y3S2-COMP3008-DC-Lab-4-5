using Business;
using DBInterface;
using DBLibrary;
using System;
using System.Drawing;
using System.Runtime.Remoting.Messaging;
using System.ServiceModel;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace Client
{
    public delegate DataStruct Search(string lastName); // delegate for searching
    public partial class MainWindow : Window
    {
        private BusinessServerInterface foob;
        private Search search;
        public MainWindow()
        {
            // Set up the window
            InitializeComponent();

            // Factory to generate remote connections to remote calls. Hides the RPC stuff
            ChannelFactory<BusinessServerInterface> foobFactory;
            NetTcpBinding tcp = new NetTcpBinding();

            // Set URL
            string URL = "net.tcp://localhost:8101/BusinessService";
            foobFactory = new ChannelFactory<BusinessServerInterface>(tcp, URL);
            foob = foobFactory.CreateChannel();
            totalItems.Text = foob.GetNumEntries().ToString();
            displayEntryByIndex(0); // Display the first entry by default
        }
        private void goButton_Click(object sender, RoutedEventArgs e)
        {
            int index = 0;
            index = Int32.Parse(indexBox.Text);
            try
            {
                displayEntryByIndex(index);
            } 
            catch (Exception ex) // TODO: Update to a more specific exception 
            {
                // Handle any exceptions that may occur, such as format exceptions or index out of range
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void displayEntryByIndex(int index)
        {
            string fName = "", lName = "";
            int bal = 0;
            uint acct = 0, pin = 0;
            Bitmap image = null;

            try
            {
                foob.GetValuesForEntry(index, out acct, out pin, out bal, out fName, out lName, out image);
                fNameBox.Text = fName;
                lNameBox.Text = lName;
                balBox.Text = bal.ToString("C");
                acctNoBox.Text = acct.ToString();
                pinBox.Text = pin.ToString("D4");
                imageBox.Source = Imaging.CreateBitmapSourceFromHBitmap(image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                image.Dispose();

            }
            catch (FaultException<IndexOutOfRangeFault> ex)
            {
                MessageBox.Show("Error: " + ex.Detail.Issue, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void searchButton_Click(object sender, RoutedEventArgs e)
        {
            string lName = searchLastNameBox.Text.Trim();

            if (string.IsNullOrEmpty(lName))
            {
                MessageBox.Show("Please enter a last name to search for.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            search = SearchDB;
            AsyncCallback callback;
            callback = this.OnSearchCompletion;

            IAsyncResult result = search.BeginInvoke(lName, callback, null);
        }

        private DataStruct SearchDB(string lastName)
        {
            toggleEditAccess();

            foob.SearchByLastName(lastName, out int index, out uint acctNo, out uint pin, out int bal, out string fName, out Bitmap image);
            if (index != -1)
            {
                DataStruct result = new DataStruct();
                result.index = index;
                result.acctNo = acctNo;
                result.pin = pin;
                result.balance = bal;
                result.firstName = fName;
                result.lastName = lastName;
                result.image = image;
                return result;
            }
            return null;
        }

        private void UpdateGui(DataStruct inData)
        {
            if(inData == null)
            {
                MessageBox.Show("No entry found for last name", "Search Result", MessageBoxButton.OK, MessageBoxImage.Information);
                toggleEditAccess();
                return;
            }
            fNameBox.Dispatcher.Invoke(() => fNameBox.Text = inData == null ? fNameBox.Text : inData.firstName);
            lNameBox.Dispatcher.Invoke(() => lNameBox.Text = inData == null ? lNameBox.Text : inData.lastName);
            balBox.Dispatcher.Invoke(() => balBox.Text = inData == null ? balBox.Text : inData.balance.ToString("C"));
            acctNoBox.Dispatcher.Invoke(() => acctNoBox.Text = inData == null ? acctNoBox.Text : inData.acctNo.ToString());
            pinBox.Dispatcher.Invoke(() => pinBox.Text = inData == null ? pinBox.Text : inData.pin.ToString("D4"));
            indexBox.Dispatcher.Invoke(() => indexBox.Text = inData == null ? indexBox.Text : inData.index.ToString());
            imageBox.Dispatcher.Invoke(() =>
            {
                if(inData == null) return;
                imageBox.Source = Imaging.CreateBitmapSourceFromHBitmap(inData.image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                inData.image.Dispose();
            });
            toggleEditAccess();
        }

        private void OnSearchCompletion(IAsyncResult asyncResult)
        {
            DataStruct result = null;
            Search search = null;
            AsyncResult asyncObj = (AsyncResult) asyncResult;
            if(asyncObj.EndInvokeCalled == false)
            {
                search = (Search) asyncObj.AsyncDelegate;
                result = search.EndInvoke(asyncResult);
                UpdateGui(result);
            }
            else
            {
                MessageBox.Show("No entry found for last name", "Search Result", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            asyncObj.AsyncWaitHandle.Close();
        }

        private void toggleEditAccess()
        {
            Dispatcher.Invoke(() =>
            {
                fNameBox.IsReadOnly = !fNameBox.IsReadOnly;
                lNameBox.IsReadOnly = !lNameBox.IsReadOnly;
                balBox.IsReadOnly = !balBox.IsReadOnly;
                acctNoBox.IsReadOnly = !acctNoBox.IsReadOnly;
                pinBox.IsReadOnly = !pinBox.IsReadOnly;
                indexBox.IsReadOnly = !indexBox.IsReadOnly;

                goButton.IsEnabled = !goButton.IsEnabled;
                searchButton.IsEnabled = !searchButton.IsEnabled;
                progressBar.IsIndeterminate = !progressBar.IsIndeterminate;
            });
        }
    }
}
