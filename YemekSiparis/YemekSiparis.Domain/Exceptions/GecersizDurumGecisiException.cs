using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Exceptions
{
    public class GecersizDurumGecisiException : Exception
    {
        public GecersizDurumGecisiException(string mevcut, string hedef) : base($"Sipariş '{mevcut}' durumundan '{hedef}' durumuna geçirilemez.") { }
    }
}
