using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.Repository
{
    public class SubUnsurRepository: GenericRepository<t_sub_unsur>
    {
        public SubUnsurRepository(SosiometriEntities context)
            : base(context)
        {
        }
        public List<t_sub_unsur> GetAll()
        {
            return context.t_sub_unsur.ToList();
        }

    }
}