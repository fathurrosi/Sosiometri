using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace TestApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Cek data peserta dari e-peserta
            //string URL = "http://localhost:212/Test/api/Login/xC1uuUo2P3z4lvxC1uuUo2P3z4lv/fathur/password";

            string myParameters = "uniquekey=xC1uuUo2P3z4lvxC1uuUo2P3z4lv&username=" + "fathur" + "&password=" + "password";

            //using (WebClient wc = new WebClient())
            //{
            //    wc.Headers[HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
            //    string HtmlResult = wc.UploadString(URL, myParameters);

            //    HtmlResult = HtmlResult.Replace('"', ' ').Trim();
            //}

            using (var client = new HttpClient())
            {
                //client.BaseAddress = new Uri("http://localhost:212/Test/api/Login/fathur");
                var uri = new Uri("http://localhost:212/Test/api/Login?" + myParameters);
                var response = client.GetAsync(uri).Result;
                var a = response.Content.ReadAsStringAsync();
                MessageBox.Show(a.Result.ToString());
            }


        }

        public static string HMACSHA1(string key, string dataToSign)
        {
            Byte[] secretBytes = UTF8Encoding.UTF8.GetBytes(key);
            HMACSHA1 hmac = new HMACSHA1(secretBytes);

            Byte[] dataBytes = UTF8Encoding.UTF8.GetBytes(dataToSign);
            Byte[] calcHash = hmac.ComputeHash(dataBytes);
            String calcHashString = Convert.ToBase64String(calcHash);
            return calcHashString;
        }


        public string ToBase64EncodedHmacSha1(string data, string key, bool rawOutput = false)
        {
            bool result;

            if (bool.TryParse(key, out result))
            {
                key = result ? 1.ToString() : 0.ToString();
            }

            var keyBytes = Encoding.UTF8.GetBytes(key);
            var dataBytes = Encoding.UTF8.GetBytes(data);

            using (var hmac = new HMACSHA1(keyBytes))
            {
                var hash = hmac.ComputeHash(dataBytes);

                if (rawOutput)
                {
                    // output: raw binary
                    return Convert.ToBase64String(hash);
                }

                // Convert an array of bytes to a string of hex digits.
                var hex = string.Concat(hash.Select(x => x.ToString("x2").ToLower()));

                var hexBytes = Encoding.UTF8.GetBytes(hex);

                // output: lowercase hexits
                return Convert.ToBase64String(hexBytes);
            }
        }

        protected string ToHmacSha1(string key, string message)
        {
            System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
            byte[] keyByte = encoding.GetBytes(key);

            HMACMD5 hmacmd5 = new HMACMD5(keyByte);
            HMACSHA1 hmacsha1 = new HMACSHA1(keyByte);

            byte[] messageBytes = encoding.GetBytes(message);
            //byte[] hashmessage = hmacmd5.ComputeHash(messageBytes);
            //this.hmac1.Text = ByteToString(hashmessage);

            byte[] hashmessage = hmacsha1.ComputeHash(messageBytes);
            return string.Format("{0}", ByteToString(hashmessage)).ToLower();

        }
        public static string ByteToString(byte[] buff)
        {
            string sbinary = "";

            for (int i = 0; i < buff.Length; i++)
            {
                sbinary += buff[i].ToString("X2"); // hex format
            }
            return (sbinary);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string reqId = "00065";
            string ipAddress = "118.137.159.118";
            string date = DateTime.Now.ToString("yyyy-MM-dd");
            string time = DateTime.Now.ToString("HH:mm:ss");
            string str = reqId + ipAddress + date + time;
            string trfdate = "2018-01-02";
            string raw = "rtggw";
            //string hash_hmac = "e435b92fa1a32cd770238f78fd3de975c459fd24";// HMACSHA1(raw, str);
            string hash_hmac = ToHmacSha1(raw, str);

            var output = new
            {
                authKey = hash_hmac,
                reqId = reqId,
                txDate = date,
                txHour = time,
                userGtw = raw,
                channelId = "13",
                trfdate = trfdate,
                trftype = "3",
                ndata = "1",
            };

            string jsonEncode = JsonConvert.SerializeObject(output);

            ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create("https://demo.collega.co.id/Gateway/gateway/services/v2/postData");

            req.Method = "POST";
            req.ContentType = "application/json";
            req.ContentLength = jsonEncode.Length;

            req.UseDefaultCredentials = true;
            req.PreAuthenticate = true;
            req.Credentials = CredentialCache.DefaultCredentials;

            StreamWriter streamOut = new StreamWriter(req.GetRequestStream());
            streamOut.Write(jsonEncode);
            streamOut.Close();
            StreamReader streamIn = new StreamReader(req.GetResponse().GetResponseStream());
            string strResponse = streamIn.ReadToEnd();
            streamIn.Close();
        }

        public bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
    }
}
