using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Exceptions
{
    public class StokYetersizException : Exception
    {
        public StokYetersizException(string urunAdi) : base ($"'{urunAdi}' şu anda stokta yok.") { }
    }

    
}
