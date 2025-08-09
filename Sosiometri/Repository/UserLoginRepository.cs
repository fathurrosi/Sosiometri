using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;

namespace Sosiometri.Repository
{
    public class UserLoginRepository : GenericRepository<t_user_login>
    {
        public UserLoginRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public t_user_login GetByUsername(string username)
        {
            t_user_login item = context.t_user_login.OrderByDescending(t => t.id).Where(t => t.username == username).FirstOrDefault();
            return item;
        }
    }
}