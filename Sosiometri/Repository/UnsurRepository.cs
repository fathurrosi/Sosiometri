using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.Repository
{
    public class UnsurRepository : GenericRepository<t_unsur>
    {
        public UnsurRepository(SosiometriEntities context)
            : base(context)
        {
        }

        
    }
}