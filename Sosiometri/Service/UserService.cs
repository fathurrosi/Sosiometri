using Sosiometri.Models;
using Sosiometri.UnitWork;
using Sosiometri.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Sosiometri.Service
{
    public class UserService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();

        public List<m_user> GetAllUser()
        {
            return unitOfWork.UserRepository.Get().ToList();
        }

        public m_user GetUser(int id)
        {
            return unitOfWork.UserRepository.GetByID(id);
        }

        public void AddUser(m_user user)
        {
            user.password = EncodeString.SHA1(user.password);
            user.status = 1;
            user.created_by = Utilities.GetCurrentUsername();
            user.created_date = DateTime.Now;

            unitOfWork.UserRepository.Insert(user);
            unitOfWork.Save();
        }

        public void UpdateUser(m_user user)
        {
            var currentUser = GetUser(user.id);

            if (!String.IsNullOrEmpty(user.password))
            {
                currentUser.password = EncodeString.SHA1(user.password);
            }

            currentUser.name = user.name;
            currentUser.email = user.email;
            currentUser.id_role = user.id_role;
            currentUser.place_of_birth = user.place_of_birth;
            currentUser.date_of_birth = user.date_of_birth;
            currentUser.id_card_no = user.id_card_no;
            currentUser.gender = user.gender;
            currentUser.address = user.address;
            currentUser.last_education = user.last_education;
            currentUser.job = user.job;
            currentUser.agency_name = user.agency_name;
            currentUser.phone_no = user.phone_no;
            currentUser.status = user.status;
            currentUser.updated_by = Utilities.GetCurrentUsername();
            currentUser.updated_date = DateTime.Now;

            unitOfWork.UserRepository.Update(currentUser);
            unitOfWork.Save();
        }

        public void DeleteUser(int id)
        {
            var user = unitOfWork.UserRepository.GetByID(id);
            unitOfWork.UserRepository.Delete(user);
            unitOfWork.Save();
        }

        public void LoggedIn(string username, string ipAddress)
        {
            //t_user_login existing = unitOfWork.UserLoginRepository.GetByUsername(username);
            //if (existing != null)
            //{
            //    existing.logout_time = DateTime.Now;
            //    unitOfWork.UserLoginRepository.Update(existing);
            //}
            //else
            //{
            unitOfWork.UserLoginRepository.Insert(new t_user_login() { username = username, ip_address = ipAddress, login_time = DateTime.Now });
            //}
            unitOfWork.Save();
        }

        public void LoggedOut(string username, string ipAddress)
        {
            t_user_login existing = unitOfWork.UserLoginRepository.GetByUsername(username);

            if (existing != null)
            {
                existing.ip_address = ipAddress;
                existing.logout_time = DateTime.Now;
                unitOfWork.UserLoginRepository.Update(existing);
                unitOfWork.Save();
            }
        }

        public void Dispose()
        {
            unitOfWork.Dispose();
        }

        public List<m_role> GetAllRole()
        {
            return unitOfWork.RoleRepository.Get().ToList();
        }

        public t_participant Login(string username)
        {
            t_participant user = unitOfWork.PesertaRepository.GetByUsername(username);
            if (user != null)
            {
                return user;
            }
            return null;
        }

        public m_user Login(string username, string password)
        {
            m_user user = unitOfWork.UserRepository.findByUsername(username);
            if (user != null)
            {
                if (user.password != null && user.password.Equals(EncodeString.SHA1(password)))
                {
                    return user;
                }
            }
            return null;
        }
    }
}