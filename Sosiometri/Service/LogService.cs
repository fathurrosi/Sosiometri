using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;
using Sosiometri.Util;

namespace Sosiometri.Service
{
    public class LogService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();
        public void LogInfo(string message)
        {
            t_log log = new t_log();
            log.Username = Utilities.GetCurrentUsername();
            log.ip_address = Utilities.GetIPAddress();
            log.created = DateTime.Now;
            log.log_type = "INFORMATION";
            log.Message = message;
            unitOfWork.LogRepository.Insert(log);
            unitOfWork.Save();
        }
        public void LogError(string ErrorMessage)
        {
            t_log log = new t_log();
            log.Username = Utilities.GetCurrentUsername();
            log.created = DateTime.Now;
            log.log_type = "ERROR";
            log.ip_address = Utilities.GetIPAddress();
            log.Message = ErrorMessage;
            unitOfWork.LogRepository.Insert(log);
            unitOfWork.Save();
        }

    }
}