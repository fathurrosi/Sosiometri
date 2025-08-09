using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.Repository
{
    public class LogRepository : GenericRepository<t_log>
    {
        public LogRepository(SosiometriEntities context)
            : base(context)
        {
        }

    }
}