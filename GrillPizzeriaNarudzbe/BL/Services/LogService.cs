using AutoMapper;
using BL.DTOs;
using BL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class LogService : ILogService
    {
        private readonly ILogRepository _repo;
        private readonly IMapper _mapper;
        public LogService(ILogRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task AddLog(string level, string message)
        {
            if (string.IsNullOrWhiteSpace(level) || string.IsNullOrWhiteSpace(message))
                return;

            try
            {
                var log = new Log { Level = level, Message = message };
                await _repo.Add(log);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"LOG ERROR: {ex.Message}");
            }
        }

        public async Task<int> Count() => await _repo.Count();

        public async Task<IEnumerable<LogDto>> GetLast(int n)
        {
            var logs = await _repo.GetLast(n);
            return _mapper.Map<IEnumerable<LogDto>>(logs);
        }

    }
}
