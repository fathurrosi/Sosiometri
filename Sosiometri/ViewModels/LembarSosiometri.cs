using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.ViewModels
{
    public class PaticipantScore
    {
        public PaticipantScore()
        {
            JawabanList = new List<t_participant_nilai>();
        }
        public int Index { get; set; }
        public int ParticipantId { get; set; }
        public string PaticipantName { get; set; }
        public List<string> SubUnsurGroupList { get; set; }
        public List<t_participant_nilai> JawabanList { get; set; }
        public int Score { get; set; }
        public int Penilai { get; set; }
        public int AngkatanId { get; set; }


    }
    public class LembarSosiometri
    {
        public LembarSosiometri()
        {
            ParticipantList = new List<t_participant>();
            UnsurList = new List<t_unsur>();
            SubUnsurList = new List<t_sub_unsur>();
            ParticipantScoreList = new List<PaticipantScore>();
        }
        public t_kelompok Kelompok { get; set; }
        public t_ujian Ujian { get; set; }
        public List<PaticipantScore> ParticipantScoreList { get; set; }
        public List<t_participant> ParticipantList { get; set; }
        public List<t_unsur> UnsurList { get; set; }
        public List<t_sub_unsur> SubUnsurList { get; set; }
    }
}