using Sosiometri.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sosiometri.ViewModels
{
    public class UserEdit
    {
        [HiddenInput]
        public int id { get; set; }

        
        [Display(Name = "Nama")]
        public string name { get; set; }

        
        [Display(Name = "Username")]
        public string username { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string password { get; set; }

        
        [Display(Name = "Role")]
        public int id_role { get; set; }

        [Display(Name = "Tempat Lahir")]
        public string place_of_birth { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        [Display(Name = "Tanggal Lahir")]
        public Nullable<DateTime> date_of_birth { get; set; }

        [Display(Name = "No Kartu Identitas")]
        public string id_card_no { get; set; }

        [Display(Name = "Jenis Kelamin")]
        public Nullable<sbyte> gender { get; set; }

        [Display(Name = "Alamat")]
        public string address { get; set; }

        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email")]
        public string email { get; set; }

        [Display(Name = "Pendidikan Terakhir")]
        public string last_education { get; set; }

        [Display(Name = "Pekerjaan")]
        public string job { get; set; }

        [Display(Name = "Nama Agensi")]
        public string agency_name { get; set; }

        [Display(Name = "No Telp")]
        public string phone_no { get; set; }

        [Display(Name = "Foto")]
        public string image_url { get; set; }

        
        [Display(Name = "Status")]
        public Nullable<sbyte> status { get; set; }
    }


    public class UserView
    {
        [HiddenInput]
        public int id { get; set; }

        
        [Display(Name = "Nama")]
        public string name { get; set; }

        
        [Display(Name = "Username")]
        public string username { get; set; }    
        
        [Display(Name = "Role")]
        public string role{ get; set; }

        [Display(Name = "Tempat Lahir")]
        public string place_of_birth { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        [Display(Name = "Tanggal Lahir")]
        public Nullable<DateTime> date_of_birth { get; set; }

        [Display(Name = "No Kartu Identitas")]
        public string id_card_no { get; set; }

        [Display(Name = "Jenis Kelamin")]
        public string gender { get; set; }

        [Display(Name = "Alamat")]
        public string address { get; set; }

        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email")]
        public string email { get; set; }

        [Display(Name = "Pendidikan Terakhir")]
        public string last_education { get; set; }

        [Display(Name = "Pekerjaan")]
        public string job { get; set; }

        [Display(Name = "Nama Agensi")]
        public string agency_name { get; set; }

        [Display(Name = "No Telp")]
        public string phone_no { get; set; }

        [Display(Name = "Foto")]
        public string image_url { get; set; }

        
        [Display(Name = "Status")]
        public string status { get; set; }
    }
}