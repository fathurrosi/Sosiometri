using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Sosiometri.ViewModels
{
    public class PesertaEdit
    {
        [HiddenInput]
        public int id { get; set; }
        [HiddenInput]
        public string username { get; set; }
        [HiddenInput]
        public string generation { get; set; }
        [Required]
        [Display(Name = "Nama Peserta")]
        public string participant_name { get; set; }

        [Display(Name = "Titel Depan")]
        public string title_ahead { get; set; }

        [Display(Name = "Titel Belakang")]
        public string title_behind { get; set; }

        [Display(Name = "Url")]
        public string image_url { get; set; }

        [Display(Name = "Jabatan")]
        public string job { get; set; }

        [Display(Name = "Nama Agensi")]
        public string agency_name { get; set; }

        [Display(Name = "Alamat Agensi")]
        public string agency_address { get; set; }

        [Display(Name = "No. Agensi")]
        public string agency_phone_no { get; set; }
        [Required]
        [Display(Name = "NIP.")]
        public string nip { get; set; }

        [Display(Name = "Posisi")]
        public string POSITION { get; set; }

        [Display(Name = "Seksi")]
        public string section { get; set; }

        [Display(Name = "Tingkatan Posisi")]
        public string rank_position { get; set; }
        [Required]
        [Display(Name = "Tempat Lahir")]
        public string place_of_birth { get; set; }
        [Required]
        [Display(Name = "Tanggal Lahir")]
        public string date_of_birth { get; set; }
        [Required]
        [Display(Name = "No. KTP")]
        public string id_card_no { get; set; }
        [Required]
        [Display(Name = "Alamat")]
        public string address { get; set; }
        [Required]
        [Display(Name = "No. Telp")]
        public string phone_no { get; set; }
        [Required]
        [Display(Name = "Email")]
        public string email { get; set; }
        [Required]
        [Display(Name = "Jenis Kelamin")]
        public string gender { get; set; }
        [Required]
        [Display(Name = "Agama")]
        public string religion { get; set; }

        [Display(Name = "Klan")]
        public string clan { get; set; }
        [Required]
        [Display(Name = "Status")]
        public string STATUS { get; set; }

    }
}