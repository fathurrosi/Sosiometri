using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.Repository
{
    public class KelompokRepository : GenericRepository<t_kelompok>
    {
        public KelompokRepository(SosiometriEntities context)
            : base(context)
        {
        }

        //public List<t_kelompok> GetKelompok(int participantId, int angkatanId)
        //{
        //    List<t_kelompok> items = (from tk in context.t_kelompok
        //                              join tpk in context.t_participant_kelompok on tk.id equals tpk.id_kelompok
        //                              join tm in context.t_materi on tk.id_materi equals tm.id
        //                              join tu in context.t_ujian on tm.id equals tu.id_materi.Value  
        //                              where tpk.id_participant== participantId 
        //                              && tk.id_angkatan == angkatanId
        //                              && tu.mulai <= DateTime.Now && DateTime.Now >= tu.selesai).ToList();
                                         

            

        //    return items;
        //}

    }

    public class BobotRepository : GenericRepository<t_bobot>
    {
        public BobotRepository(SosiometriEntities context)
            : base(context)
        {
        }
    }
}