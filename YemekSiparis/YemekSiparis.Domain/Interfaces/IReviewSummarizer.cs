using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IReviewSummarizer
    {
        string Ad { get; }
        Task<string> OzetleAsync(string restoranAdi, IReadOnlyList<Review> yorumlar);
    }
}
