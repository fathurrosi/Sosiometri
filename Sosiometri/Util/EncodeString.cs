using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace Sosiometri.Util
{
    public class ConfigSetting
    {
        public static string PesertaURI
        {
            get { return ConfigurationManager.AppSettings["PesertaURI"]; }
        }
        public static string LoginURI
        {
            get { return ConfigurationManager.AppSettings["LoginURI"]; }
        }
        public static string PesertaUniqueKey
        {
            get { return ConfigurationManager.AppSettings["PesertaUniqueKey"]; }
        }
        public static string PesertaTable
        {
            get { return ConfigurationManager.AppSettings["PesertaTable"]; }
        }
        public static string PenghargaanTable
        {
            get { return ConfigurationManager.AppSettings["PenghargaanTable"]; }
        }
        public static string PendidikanTable
        {
            get { return ConfigurationManager.AppSettings["PendidikanTable"]; }
        }
        public static string PengalamanTable
        {
            get { return ConfigurationManager.AppSettings["PengalamanTable"]; }
        }
        public static string AnakTable
        {
            get { return ConfigurationManager.AppSettings["AnakTable"]; }
        }
        public static string BahasaTable
        {
            get { return ConfigurationManager.AppSettings["BahasaTable"]; }
        }
        public static string KeterampilanLainTable
        {
            get { return ConfigurationManager.AppSettings["KeterampilanLainTable"]; }
        }
        public static string KepangkatanTable
        {
            get { return ConfigurationManager.AppSettings["KepangkatanTable"]; }
        }
        public static string SaudaraTable
        {
            get { return ConfigurationManager.AppSettings["SaudaraTable"]; }
        }


    }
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
            try
            {
                return string.Format("{0}", HttpContext.Current.Session["UserName"]);
            }
            catch (Exception ex)
            {
                return "";
            }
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