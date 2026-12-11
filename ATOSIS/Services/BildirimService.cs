using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ATOSIS.Data;
using ATOSIS.Models;
using Microsoft.EntityFrameworkCore;

namespace ATOSIS.Services
{
    public class BildirimService : IBildirimService
    {
        private const int KomisyonTurBirimId = 1;
        private const int KomisyonTurAtddikId = 2;

        private readonly AppDbContext _context;

        public BildirimService(AppDbContext context)
        {
            _context = context;
        }

        public async Task BildirBasvuruOlusturulduAsync(Basvuru basvuru)
        {
            var kod = BasvuruKodu(basvuru);
            await OlusturAsync(
                basvuru.KullaniciId,
                basvuru.Id,
                "BASVURU_OLUSTURULDU",
                "Başvurunuz Oluşturuldu",
                $"{kod} numaralı başvurunuz başarıyla oluşturuldu.",
                "user-applications");

            var kullanici = await _context.Kullanicilar.AsNoTracking()
                .FirstOrDefaultAsync(k => k.Id == basvuru.KullaniciId);
            if (kullanici?.FakultesiId == null) return;

            var adSoyad = AdSoyad(kullanici);
            var birimUyeleri = await GetBirimKomisyonUyeKullaniciIdleriAsync(kullanici.FakultesiId.Value, kullanici.BolumId);
            foreach (var uyeId in birimUyeleri)
            {
                await OlusturAsync(
                    uyeId,
                    basvuru.Id,
                    "YENI_BASVURU_BIRIM",
                    "Yeni Başvuru",
                    $"{adSoyad} tarafından {kod} numaralı yeni bir başvuru oluşturuldu.",
                    "incoming-apps");
            }
        }

        public async Task BildirBirimKomisyonSonucAsync(Basvuru basvuru, int durumId)
        {
            if (durumId is not (3 or 4 or 5)) return;

            var kod = BasvuruKodu(basvuru);
            var (baslik, mesaj) = durumId switch
            {
                3 => ("Birim Komisyonu Onayı",
                    $"Birim Komisyonu süreci tamamlandı. {kod} numaralı başvurunuz onaylandı."),
                4 => ("Birim Komisyonu Reddi",
                    $"Birim Komisyonu süreci tamamlandı. {kod} numaralı başvurunuz reddedildi."),
                _ => ("Revize Talebi",
                    $"Birim Komisyonu sürecinden revize talep edildi. {kod} numaralı başvurunuzda düzeltme yapmanız gerekmektedir.")
            };

            await OlusturAsync(
                basvuru.KullaniciId,
                basvuru.Id,
                "BIRIM_SONUC",
                baslik,
                mesaj,
                "user-applications");
        }

        public async Task BildirAtddikSonucAsync(Basvuru basvuru, int durumId)
        {
            if (durumId is not (3 or 4 or 5)) return;

            var kod = BasvuruKodu(basvuru);
            var (baslik, mesaj) = durumId switch
            {
                3 => ("ATDDİK Onayı",
                    $"ATDDİK süreci tamamlandı. {kod} numaralı başvurunuz onaylandı."),
                4 => ("ATDDİK Reddi",
                    $"ATDDİK süreci tamamlandı. {kod} numaralı başvurunuz reddedildi."),
                _ => ("ATDDİK Revize Talebi",
                    $"ATDDİK tarafından revize talep edildi. {kod} numaralı başvurunuzda düzeltme yapmanız gerekmektedir.")
            };

            await OlusturAsync(
                basvuru.KullaniciId,
                basvuru.Id,
                "ATDDIK_SONUC",
                baslik,
                mesaj,
                "user-applications");
        }

        public async Task BildirAtddikYeniBasvuruAsync(Basvuru basvuru)
        {
            var kullanici = await _context.Kullanicilar.AsNoTracking()
                .FirstOrDefaultAsync(k => k.Id == basvuru.KullaniciId);
            var adSoyad = AdSoyad(kullanici);
            var kod = BasvuruKodu(basvuru);

            await OlusturAsync(
                basvuru.KullaniciId,
                basvuru.Id,
                "ATDDIK_SEVK",
                "ATDDİK İncelemesine Sevk",
                $"{kod} numaralı başvurunuz ATDDİK incelemesine sevk edildi.",
                "user-applications");

            var atddikUyeleri = await GetAtddikKomisyonUyeKullaniciIdleriAsync();
            foreach (var uyeId in atddikUyeleri)
            {
                await OlusturAsync(
                    uyeId,
                    basvuru.Id,
                    "YENI_BASVURU_ATDDIK",
                    "ATDDİK — Yeni Başvuru",
                    $"{adSoyad} — {kod} numaralı başvuru ATDDİK incelemesine geldi.",
                    "incoming-apps");
            }
        }

        public async Task BildirRevizeTamamlandiAsync(Basvuru basvuru, bool atddikRevize)
        {
            var kullanici = await _context.Kullanicilar.AsNoTracking()
                .FirstOrDefaultAsync(k => k.Id == basvuru.KullaniciId);
            var adSoyad = AdSoyad(kullanici);
            var kod = BasvuruKodu(basvuru);

            // Sadece bu başvuruda revize mesajı göndermiş veya Revize (KararId=5) oyu vermiş KİŞİSEL üyeleri bul
            var mesajGonderenUyeIds = await _context.BasvuruRevizeMesajlari.AsNoTracking()
                .Where(m => m.BasvuruId == basvuru.Id && m.GonderenRol == "KOMISYON")
                .Select(m => m.GonderenKullaniciId)
                .Distinct()
                .ToListAsync();

            var revizeOyuVerenUyeIds = await _context.KomisyonDegerlendirmeleri.AsNoTracking()
                .Include(kd => kd.KomisyonUye)
                .Where(kd => kd.BasvuruId == basvuru.Id && kd.KararId == 5 && kd.KomisyonUye != null)
                .Select(kd => kd.KomisyonUye!.KullaniciId)
                .Distinct()
                .ToListAsync();

            var hedefUyeIds = mesajGonderenUyeIds
                .Union(revizeOyuVerenUyeIds)
                .Distinct()
                .ToList();

            int hedefRolId = atddikRevize ? 4 : 3;
            string tip = atddikRevize ? "REVIZE_TAMAMLANDI_ATDDIK" : "REVIZE_TAMAMLANDI_BIRIM";
            string komisyonAdi = atddikRevize ? "ATDDİK incelemesine" : "Birim Komisyonuna";

            foreach (var uyeId in hedefUyeIds)
            {
                await OlusturAsync(
                    uyeId,
                    basvuru.Id,
                    tip,
                    "Revize Tamamlandı",
                    $"{adSoyad} — {kod} numaralı başvuruda revize tamamlandı. {komisyonAdi} geri gönderildi.",
                    "incoming-apps",
                    hedefRolId);
            }
        }

        public async Task BildirItirazGeldiAsync(Basvuru basvuru)
        {
            var kullanici = await _context.Kullanicilar.AsNoTracking()
                .FirstOrDefaultAsync(k => k.Id == basvuru.KullaniciId);
            var adSoyad = AdSoyad(kullanici);
            var kod = BasvuruKodu(basvuru);

            var atddikUyeleri = await GetAtddikKomisyonUyeKullaniciIdleriAsync();
            foreach (var uyeId in atddikUyeleri)
            {
                await OlusturAsync(
                    uyeId,
                    basvuru.Id,
                    "ITIRAZ_GELDI",
                    "İtiraz Bildirimi",
                    $"{adSoyad} — {kod} numaralı başvuruya itiraz edildi.",
                    "incoming-apps");
            }
        }

        private async Task OlusturAsync(int kullaniciId, int? basvuruId, string tip, string baslik, string mesaj, string hedefView, int? hedefRolId = null)
        {
            _context.Bildirimler.Add(new Bildirim
            {
                KullaniciId = kullaniciId,
                BasvuruId = basvuruId,
                Tip = tip,
                Baslik = baslik,
                Mesaj = mesaj,
                HedefView = hedefView,
                HedefRolId = hedefRolId,
                OkunduMu = false,
                OlusturmaTarihi = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }

        private static string BasvuruKodu(Basvuru basvuru) =>
            string.IsNullOrWhiteSpace(basvuru.BasvuruKod) ? $"#{basvuru.Id}" : basvuru.BasvuruKod;

        private static string AdSoyad(Kullanici? kullanici)
        {
            if (kullanici == null) return "Başvuru sahibi";
            var ad = (kullanici.Ad ?? "").Trim();
            var soyad = (kullanici.Soyad ?? "").Trim();
            var full = $"{ad} {soyad}".Trim();
            return string.IsNullOrEmpty(full) ? "Başvuru sahibi" : full;
        }

        private async Task<List<int>> GetBirimKomisyonUyeKullaniciIdleriAsync(int fakulteId, int? bolumId)
        {
            var komisyonlar = await _context.Komisyonlar.AsNoTracking()
                .Where(k => k.FakulteId == fakulteId)
                .ToListAsync();
            var bounds = BuildFakulteBolumsuzBirimTurMinMax(komisyonlar);

            var birimKomisyonIds = komisyonlar
                .Where(k => KomisyonBirimSayilir(k, bounds))
                .Where(k => bolumId == null || k.BolumId == null || k.BolumId == bolumId)
                .Select(k => k.Id)
                .ToList();

            if (birimKomisyonIds.Count == 0) return new List<int>();

            return await _context.KomisyonUyeleri.AsNoTracking()
                .Where(ku => birimKomisyonIds.Contains(ku.KomisyonId) && ku.AktifMi)
                .Select(ku => ku.KullaniciId)
                .Distinct()
                .ToListAsync();
        }

        private async Task<List<int>> GetAtddikKomisyonUyeKullaniciIdleriAsync()
        {
            var komisyonlar = await _context.Komisyonlar.AsNoTracking().ToListAsync();
            var bounds = BuildFakulteBolumsuzBirimTurMinMax(komisyonlar);
            var atddikIds = komisyonlar
                .Where(k => KomisyonAtddikSayilir(k, bounds))
                .Select(k => k.Id)
                .ToList();

            if (atddikIds.Count == 0) return new List<int>();

            return await _context.KomisyonUyeleri.AsNoTracking()
                .Where(ku => atddikIds.Contains(ku.KomisyonId) && ku.AktifMi)
                .Select(ku => ku.KullaniciId)
                .Distinct()
                .ToListAsync();
        }

        private static Dictionary<int, (int MinT1, int MaxT1, int CountT1)> BuildFakulteBolumsuzBirimTurMinMax(IEnumerable<Komisyon> rows)
        {
            var d = new Dictionary<int, (int, int, int)>();
            foreach (var g in rows
                         .Where(k => k.FakulteId != null && k.BolumId == null && k.KomisyonTurId == KomisyonTurBirimId)
                         .GroupBy(k => k.FakulteId!.Value))
            {
                var ids = g.Select(x => x.Id).ToList();
                d[g.Key] = (ids.Min(), ids.Max(), ids.Count);
            }
            return d;
        }

        private static bool KomisyonAtddikSayilir(Komisyon? k, IReadOnlyDictionary<int, (int MinT1, int MaxT1, int CountT1)> bounds)
        {
            if (k == null) return false;
            if (k.KomisyonTurId == KomisyonTurAtddikId) return true;
            if (k.KomisyonTurId != KomisyonTurBirimId || k.BolumId != null || k.FakulteId == null) return false;
            if (!bounds.TryGetValue(k.FakulteId.Value, out var b)) return false;
            return b.CountT1 == 2 && b.MaxT1 > b.MinT1 && k.Id == b.MaxT1;
        }

        private static bool KomisyonBirimSayilir(Komisyon? k, IReadOnlyDictionary<int, (int MinT1, int MaxT1, int CountT1)> bounds)
        {
            if (k == null || k.KomisyonTurId != KomisyonTurBirimId) return false;
            if (k.BolumId != null) return true;
            if (k.FakulteId == null) return false;
            if (!bounds.TryGetValue(k.FakulteId.Value, out var b)) return false;
            if (b.CountT1 == 2 && b.MaxT1 > b.MinT1) return k.Id == b.MinT1;
            return k.Id == b.MinT1;
        }
    }
}
