using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Models;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IQueryInterpreter
    {
        string Ad { get; }
        Task<MenuSearchFilter> YorumlaAsync(string sorgu, IReadOnlyList<string> kategoriler);
    }
}
