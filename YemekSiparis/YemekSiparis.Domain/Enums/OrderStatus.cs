using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Enums
{
    public enum OrderStatus
    {
        Alindi = 0,
        Hazirlaniyor = 1,
        Yolda = 2,
        TeslimEdildi = 3,
        Iptal = 4
    }
}
