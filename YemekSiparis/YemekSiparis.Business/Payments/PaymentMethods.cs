using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Domain.Enums;
using YemekSiparis.Domain.Exceptions;
using YemekSiparis.Domain.Interfaces;

namespace YemekSiparis.Business.Payments
{
    public class CashPayment : IPaymentMethod
    {
        public string Ad => "Kapıda Nakıt";
        public PaymentType Tip => PaymentType.Nakit;
        public bool Ode(decimal tutar) => tutar > 0;
    }

    public class CardPayment : IPaymentMethod
    {
        private readonly string _kartNo;

        public CardPayment(string kartno)
        {
            var temiz = (kartno ?? "").Replace(" ", "");
            if (temiz.Length != 16 || temiz.All(char.IsDigit)) throw new OdemeHatasiException("Kart numarası 16 haneli olmalıdır.");
            _kartNo = temiz;
        }

        public string Ad => $"Kart (**** {_kartNo[^4..]})";
        public PaymentType Tip => PaymentType.Kart;

        //Gerçek bir odeme olmadığından kart no veritabanına yazmadık.
        public bool Ode(decimal tutar) => tutar > 0;
    }
}
