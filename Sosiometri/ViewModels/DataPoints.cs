using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Sosiometri.ViewModels
{
    //DataContract for Serializing Data - required to serve in JSON format
    [DataContract]
    public class DataBarChart
    {
        public DataBarChart(string nama, double nilai)
        {
            Nilai = nilai;
            Nama = nama;
        }
        [DataMember(Name = "Nilai")]
        public double Nilai { get; set; }
        [DataMember(Name = "Nama")]
        public string Nama { get; set; }

    }

    [DataContract]
    public class DataPoint
    {
        [DataMember(Name = "date")]
        public DateTime date { get; set; }
        [DataMember(Name = "name")]
        public string name { get; set; }
        [DataMember(Name = "value")]
        public int value { get; set; }
    }
}