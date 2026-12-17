using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Business.Services;
using YemekSiparis.Domain.Entities;

namespace YemekSiparis.UI
{
    public static class Session
    {
        public static User? CurrentUser { get; set; }
        public static CartService Cart { get; set; } = new();
    }
}
