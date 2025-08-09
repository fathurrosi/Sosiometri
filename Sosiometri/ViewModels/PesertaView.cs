using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.ViewModels
{
  
    public class PesertaView : t_participant
    {
        public PesertaView() { }
        public PesertaView(t_participant p)
        {
            this.id = p.id;
            this.username = p.username;
            this.generation = p.generation;
            this.participant_name = p.participant_name;
            this.title_ahead = p.title_ahead;
            this.title_behind = p.title_behind;
            this.image_url = p.image_url;
            this.job = p.job;
            this.agency_name = p.agency_name;
            this.agency_address = p.agency_address;
            this.agency_phone_no = p.agency_phone_no;
            this.nip = p.nip;
            this.position = p.position;
            this.section = p.section;
            this.rank_position = p.rank_position;
            this.place_of_birth = p.place_of_birth;
            this.date_of_birth = p.date_of_birth;
            this.id_card_no = p.id_card_no;
            this.address = p.address;
            this.phone_no = p.phone_no;
            this.email = p.email;
            this.gender = p.gender;
            this.religion = p.religion;
            this.clan = p.clan;
            this.status = p.status;
            this.created_by = p.created_by;
            this.t_participant_angkatan = p.t_participant_angkatan;
            this.t_participant_kelompok = p.t_participant_kelompok;
            this.t_participant_nilai = p.t_participant_nilai;
            this.t_participant_nilai1 = p.t_participant_nilai1;
            this.t_participant_ujian = p.t_participant_ujian;
        }
        public bool Selected { get; set; }
    }
}