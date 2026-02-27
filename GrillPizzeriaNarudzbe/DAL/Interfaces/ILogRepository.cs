using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface ILogRepository
    {
        Task Add(Log log);
        Task<List<Log>> GetLast(int n);
        Task<int> Count();
    }
}
