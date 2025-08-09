using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebAPITest.ViewModels;

namespace WebAPITest.Controllers
{
    public class LoginController : ApiController
    {
        public string Get(string username, string password)
        {
            return "unknown username or password";
        }

        [HttpPost]
        public string TestMethod(temp3 data)
        {
            return "Hello from http post web api controller: " + data.message;
            var obj = new temp3
            {
                message = "Done",
                statusId = "1",
                result = new temp1
                {
                    branchRecv = "a",
                    branchSend = "v",
                    flgExport = "2",
                    trfDate = DateTime.Now,
                    trfNumber = "23443",
                    trfType = "Tyupe"
                }
            };

            var jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
            return jsonString;
        }

        // GET api/<controller>/5   : url to use => api/vs/5
        //[Route("api/YOURCONTROLLER/{paramOne}/{paramTwo}")]
        public string Get(string id)
        {
            var obj = new temp0
            {
                authKey = (new Guid()).ToString(),
                channelId = "1",
                regId = "645645",
                txDate = "120233",
                txHour = "00:00",
                userGtw = id,
                param = new temp1
                {
                    branchRecv = "a",
                    branchSend = "v",
                    flgExport = "2",
                    trfDate = DateTime.Now,
                    trfNumber = "23443",
                    trfType = "Tyupe"
                }
            };

            var jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
            return jsonString;
        }

        //public string Get([FromUri] string uniquekey, [FromUri]  string username, [FromUri]  string password)
        //{
        //    return "unknown username or password";
        //}


        //uniquekey=xC1uuUo2P3z4lvxC1uuUo2P3z4lv&username=" + "fathur" + "&password=" + "password"
        public string Get([FromUri] string uniquekey, [FromUri]  string username, [FromUri]  string password)
        {
            return "OK";
        }


        [HttpPost]
        public int Login([System.Web.Http.FromBody] temp0 lgn)
        {
            int ret = 0;
            try
            {
            }
            catch
            {
            }
            return ret;
        }
    }
}
