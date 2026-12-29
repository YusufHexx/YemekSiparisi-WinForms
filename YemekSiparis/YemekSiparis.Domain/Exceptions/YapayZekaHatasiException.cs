using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Exceptions
{
    public class YapayZekaHatasiException : Exception
    {
        public YapayZekaHatasiException(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }
}
