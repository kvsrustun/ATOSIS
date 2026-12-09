using ATOSIS.Data;
using ATOSIS.Models;

namespace ATOSIS.Services
{
    public class PuanHesaplamaService
    {
        private readonly AppDbContext _context;

        public PuanHesaplamaService(AppDbContext context)
        {
            _context = context;
        }

        public decimal HesaplaPuan(
            int faaliyetId,
            int indeksId,
            int? qSinifiId,
            int Id,
            int yazarSayisi,
            int yazarSirasi)
        {
            

            // 1) Dergi katsayısı
            decimal dergiKatsayi = 1m;

            var indeks = _context.Indeksler.FirstOrDefault(i => i.Id == indeksId);
            if (indeks == null)
                return 0;

            if (indeks.IndeksAdi == "SCI" || indeks.IndeksAdi == "SSCI" || indeks.IndeksAdi == "AHCI")
            {
                if (qSinifiId == null)
                    return 0;

                var q = _context.QSiniflari.FirstOrDefault(x => x.Id == qSinifiId);
                if (q == null)
                    return 0;

                dergiKatsayi = q.Katsayi;
            }
            else
            {
                var ik = _context.IndeksKatsayilari.FirstOrDefault(x => x.IndeksId == indeks.Id);
                if (ik == null)
                    return 0;

                dergiKatsayi = ik.Katsayi;
            }

            // 2) Nitelik katsayısı
            var nitelik = _context.Nitelikler.FirstOrDefault(n => n.Id == Id);
            if (nitelik == null)
                return 0;

            decimal nitelikKatsayi = nitelik.Katsayi;

            // 3) Yazar katsayısı
            decimal yazarKatsayi = (decimal)yazarSirasi / (decimal)yazarSayisi;

            // 4) Son puanı hesapla
            decimal toplamPuan = dergiKatsayi * nitelikKatsayi * yazarKatsayi;

            return Math.Round(toplamPuan, 2);
        }
    }
}
