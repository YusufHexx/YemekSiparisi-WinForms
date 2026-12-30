using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YemekSiparis.Business;

namespace YemekSiparis.UI
{
    public static class ProductImages
    {
        private static readonly Dictionary<string, Image> Onbellek = new();

      
        public static Image? Getir(string? dosyaAdi)
        {
            if (string.IsNullOrWhiteSpace(dosyaAdi)) return null;
            if (Onbellek.TryGetValue(dosyaAdi, out var varOlan)) return varOlan;

            var img = Oku(ServiceFactory.Images.TamYol(dosyaAdi), 480);
            if (img != null) Onbellek[dosyaAdi] = img;   
            return img;
        }

        public static Image? Oku(string? yol, int maxBoyut)
        {
            if (string.IsNullOrWhiteSpace(yol) || !File.Exists(yol)) return null;
            try
            {
                using var ms = new MemoryStream(File.ReadAllBytes(yol));
                using var kaynak = Image.FromStream(ms);
                var oran = Math.Min(1f, (float)maxBoyut / Math.Max(kaynak.Width, kaynak.Height));
                int w = Math.Max(1, (int)(kaynak.Width * oran));
                int h = Math.Max(1, (int)(kaynak.Height * oran));

                var kucuk = new Bitmap(w, h);
                using var g = Graphics.FromImage(kucuk);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(kaynak, 0, 0, w, h);
                return kucuk;
            }
            catch (Exception ex) when (ex is IOException or ArgumentException
                                          or OutOfMemoryException or UnauthorizedAccessException)
            {
                return null; 
            }
        }

        public static void DrawCover(Graphics g, Image img, Rectangle hedef, int yaricap)
        {
            var durum = g.Save();
            using var path = UiTheme.RoundedRect(hedef, yaricap);
            g.SetClip(path, CombineMode.Replace);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var oran = Math.Max((float)hedef.Width / img.Width, (float)hedef.Height / img.Height);
            var kw = hedef.Width / oran;
            var kh = hedef.Height / oran;
            g.DrawImage(img, hedef, (img.Width - kw) / 2, (img.Height - kh) / 2, kw, kh, GraphicsUnit.Pixel);
            g.Restore(durum);
        }
    }
}
