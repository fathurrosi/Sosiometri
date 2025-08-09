using Sosiometri.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sosiometri.Repository
{
    public class UserRepository : GenericRepository<m_user>
    {
        public UserRepository(SosiometriEntities context)
            : base(context)
        {
        }

        public m_user findByUsername(string username)
        {
            return context.m_user.SingleOrDefault(user => user.username == username);
        }
    }
}