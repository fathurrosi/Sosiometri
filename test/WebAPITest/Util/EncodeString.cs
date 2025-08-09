using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace Sosiometri.Util
{
    public class Utilities
    {
        public static decimal NilaiSosiometri(decimal skor, decimal bobotUnsur)
        {
            return skor * bobotUnsur;
        }
        public const string FORMAT_DATE = "{0:yyyy-MM-dd}";

        public static string Format(DateTime? dt)
        {
            return string.Format("{0:dd-MMM-yyyy}", dt);
        }
        public static string GetCurrentUsername()
        {
            return string.Format("{0}", HttpContext.Current.Session["UserName"]);
        }

        public static string GetIPAddress()
        {
            string ipAddress = string.Empty;
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    ipAddress = ip.ToString();
                }
            }

            //string strIP = "";

            //strIP = Request.ServerVariables["HTTP_X_FORWARDER_FOR"];

            //if (string.IsNullOrEmpty(strIP))
            //{
            //    strIP = Request.ServerVariables["REMOTE_ADDR"];
            //}

            return ipAddress;
        }
    }
    public class EncodeString
    {
        public static string SHA1(string value)
        {
            var hash = System.Security.Cryptography.SHA1.Create();
            var encoder = new System.Text.ASCIIEncoding();
            var combined = encoder.GetBytes(value ?? "");
            return BitConverter.ToString(hash.ComputeHash(combined)).ToLower().Replace("-", "");
        }
    }
}