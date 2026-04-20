using AutoMapper;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Text;
using TOOLKIT_GC_SMART.Entities;
using TOOLKIT_GC_SMART.Models;

namespace TOOLKIT_GC_SMART
{
    public class ToolkitMappingProfile : Profile
    {
        public ToolkitMappingProfile() 
        {
            CreateMap<Notification, NotificationDto>();
            CreateMap<NotificationDto, Notification>();

            CreateMap<UserEntity, UserDto>();
        }
    }
}
