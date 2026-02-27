using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class LogRepository : ILogRepository
    {
        private readonly GrillPizzeriaNarudzbeDbFinalContext _context;
        public LogRepository(GrillPizzeriaNarudzbeDbFinalContext context)
        {
            _context = context;
        }

        public async Task Add(Log log)
        {
            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<int> Count()
        => await _context.Logs.CountAsync();

        public async Task<List<Log>> GetLast(int n)
        {
            return await _context.Logs
                .OrderByDescending(l => l.Timestamp)
                .Take(n)
                .ToListAsync();
        }
    }
}
