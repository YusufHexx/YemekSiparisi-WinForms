using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YemekSiparis.Domain.Interfaces
{
    public interface IImageStorage
    {
        string Kaydet(string kaynakDosyaYolu);
        string? TamYol(string? dosyaAdi);        
        void Sil(string? dosyaAdi);
    }
}
