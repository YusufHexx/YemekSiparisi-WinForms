using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IPaymentMethod
    {
        string Ad { get; }
        bool Ode(decimal tutar);
    }
}
