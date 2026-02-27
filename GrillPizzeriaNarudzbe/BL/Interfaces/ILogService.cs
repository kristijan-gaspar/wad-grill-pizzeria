using BL.DTOs;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Interfaces
{
    public interface ILogService
    {
        Task AddLog(string level, string message);
        Task<IEnumerable<LogDto>> GetLast(int n);
        Task<int> Count();
    }
}
