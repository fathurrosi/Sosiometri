using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Sosiometri.Models;
using Sosiometri.UnitWork;
using Sosiometri.Util;

namespace Sosiometri.Service
{
    public class HomeService
    {
        private UnitOfWork unitOfWork = new UnitOfWork();
        public void Save(t_news news)
        {
            t_news item = unitOfWork.NewsRepository.GetByID(news.id);
            if (item != null)
            {
                item.news_position = news.news_position;
                item.title = news.title;
                item.content = news.content;
                item.description = news.description;
                item.updated_date = DateTime.Now;
                item.updated_by = Utilities.GetCurrentUsername();
                unitOfWork.NewsRepository.Update(item);
            }
            else
            {
                news.created_date = DateTime.Now;
                news.created_by = Utilities.GetCurrentUsername();
                unitOfWork.NewsRepository.Insert(news);
            }
            unitOfWork.Save();
        }

        public void Delete(int id)
        {
            unitOfWork.NewsRepository.Delete(id);
            unitOfWork.Save();
        }

        public t_news GetByID(int id)
        {
            return unitOfWork.NewsRepository.Get(t => t.id == id).FirstOrDefault();
        }
        public List<t_news> GetBeritaTerbaru()
        {
            List<t_news> list = new List<t_news>();
            list = unitOfWork.NewsRepository.Get(t => t.news_position > 0).ToList();
            return list;
        }


        public List<t_news> GetAll()
        {
            List<t_news> list = new List<t_news>();
            list = unitOfWork.NewsRepository.Get().ToList();
            return list;
        }
    }
}