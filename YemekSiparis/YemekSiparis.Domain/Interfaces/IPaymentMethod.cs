using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Enums;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IPaymentMethod
    {
        string Ad { get; }
        PaymentType Tip { get; }
        bool Ode(decimal tutar);
    }
}
