using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks.Dataflow;
using TOOLKIT_GC_SMART.Entities;
using TOOLKIT_GC_SMART.Models;

namespace TOOLKIT_GC_SMART.Services
{
    public interface INotificationService
    {
        //public void CreateNotification(NotificationDto dto);
        public void CreateNotifications(IEnumerable<NotificationDto> dtos);
    }
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;

        public NotificationService (AppDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        //public void CreateNotification(NotificationDto dto)
        //{
        //    var notification = _mapper.Map<Notification>(dto);
        //    _dbContext.Add(notification);
        //    _dbContext.SaveChanges();
        //}

        public void CreateNotifications(IEnumerable<NotificationDto> dtos)
        {
            var notifications = _mapper.Map<List<Notification>>(dtos);
            _dbContext.AddRange(notifications);
            _dbContext.SaveChanges();
        }

    }
}
