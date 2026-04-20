using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TOOLKIT_GC_SMART.Models;

namespace TOOLKIT_GC_SMART.Services
{
    public interface IUserService
    {
        public IEnumerable<UserDto> GetAllActiveUsers();
    }
    public class UserService : IUserService

    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;

        public UserService(AppDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public IEnumerable<UserDto> GetAllActiveUsers()
        {
            var users = _dbContext.Users
                .Where(u => u.IsActive == true)
                .ToList();

            var usersDto = _mapper.Map<List<UserDto>>(users);
            return usersDto;
        }

    }
}
