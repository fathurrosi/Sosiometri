using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;

namespace Sosiometri.Service
{
    public class SubUnsurService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();


        public t_sub_unsur GetByID(int id)
        {
            return unitOfWork.SubUnsurRepository.GetByID(id);

        }
    }
}