using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestApp
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }

    public class temp3
    {
        public string message;
        public string statusId;
        public temp1 result;
    }
    public class temp0
    {
        public string regId;
        public string authKey;
        public string txDate;
        public string txHour;
        public string userGtw;
        public string channelId;
        public temp1 param;
    }
    public class temp1
    {
        public string branchSend;
        public string branchRecv;
        public string trfNumber;
        public DateTime trfDate;
        public string trfType;
        public string flgExport;
    }
}
