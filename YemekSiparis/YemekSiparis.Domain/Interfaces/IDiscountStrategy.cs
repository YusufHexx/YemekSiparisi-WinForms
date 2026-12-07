using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IDiscountStrategy
    {
        string Ad { get; }
        decimal IndirimUygula(decimal tutar);
    }
}
