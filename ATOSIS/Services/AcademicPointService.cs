using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ATOSIS.Data;
using ATOSIS.Models;
using ATOSIS.Models.Dtos; 
using Microsoft.EntityFrameworkCore;

namespace ATOSIS.Services
{
    public class AcademicPointService : IAcademicPointService
    {
        private readonly AppDbContext _db;

        public AcademicPointService(AppDbContext db)
        {
            _db = db;
        }

        public decimal GetBasePoint(string faaliyetTuru)
        {
            var faaliyetTur = _db.FaaliyetTurleri
                .Include(ft => ft.FaaliyetKategori)
                .AsNoTracking()
                .FirstOrDefault(ft => ft.TurAdi == faaliyetTuru);

            if (faaliyetTur?.FaaliyetKategori == null)
            {
                return 30m; 
            }

            return faaliyetTur.FaaliyetKategori.MaksimumPuan > 0
                ? faaliyetTur.FaaliyetKategori.MaksimumPuan
                : 30m;
        }

        public async Task<MakaleLookupDto> GetMakaleLookupsAsync()
        {
            var indeksler = await _db.Indeksler
                .AsNoTracking()
                .Select(i => new IndeksLookupDto
                {
                    Id = i.Id,
                    Ad = i.IndeksAdi,
                    RequiresQClass = RequiresQClass(i.IndeksAdi)
                })
                .OrderBy(i => i.Ad)
                .ToListAsync();

            var qSinifGruplari = await _db.QSiniflari
                .AsNoTracking()
                .OrderBy(q => q.IndeksId)
                .ThenBy(q => q.QSinifiAdi) 
                .GroupBy(q => q.IndeksId)
                .ToDictionaryAsync(
                    g => g.Key,
                    g => g.Select(q => new QSinifiLookupDto
                    {
                        Id = q.Id,
                        IndeksId = q.IndeksId,
                        Ad = q.QSinifiAdi 
                    }).ToList()
                );

            var nitelikler = await _db.Nitelikler
                .AsNoTracking()
                .OrderBy(n => n.NitelikAdi)
                .Select(n => new SimpleLookupDto
                {
                    Id = n.Id,
                    Ad = n.NitelikAdi
                })
                .ToListAsync();

            return new MakaleLookupDto
            {
                Indeksler = indeksler,
                QSiniflari = qSinifGruplari,
                Nitelikler = nitelikler
            };
        }

        public async Task<MakaleCalculationResponse> HesaplaMakaleAsync(MakaleCalculationRequest request)
        {
            var response = new MakaleCalculationResponse();

            if (request == null)
            {
                response.Message = "Geçersiz istek.";
                response.Errors.Add("İstek gövdesi boş.");
                return response;
            }

            var currentYear = DateTime.UtcNow.Year;
            if (request.YayinYili < currentYear - 5 || request.YayinYili > currentYear)
            {
                response.Message = "Yayın yılı sadece son 5 yıl içinde olabilir.";
                response.Errors.Add($"Geçerli yıl aralığı {currentYear - 5} - {currentYear}");
                return response;
            }

            if (request.YazarSayisi < 1 || request.YazarSirasi < 1 || request.YazarSirasi > request.YazarSayisi)
            {
                response.Message = "Yazar sayısı ve sırası hatalı.";
                response.Errors.Add("Yazar sayısı >=1 olmalı ve sıra toplamdan büyük olamaz.");
                return response;
            }

            var indeks = await _db.Indeksler.AsNoTracking().FirstOrDefaultAsync(i => i.Id == request.IndeksId);
            if (indeks == null)
            {
                response.Message = "Seçilen dergi indeksi bulunamadı.";
                response.Errors.Add("Indeks verisi eksik.");
                return response;
            }

            decimal dergiKatsayi;
            if (RequiresQClass(indeks.IndeksAdi))
            {
                if (request.QSinifiId is null)
                {
                    response.Message = "Q sınıfı zorunludur.";
                    response.Errors.Add("SCI/SSCI/AHCI indeksleri için Q sınıfı seçilmelidir.");
                    return response;
                }

                var qSinifi = await _db.QSiniflari.AsNoTracking()
                    .FirstOrDefaultAsync(q => q.Id == request.QSinifiId && q.IndeksId == indeks.Id);

                if (qSinifi == null)
                {
                    response.Message = "Q sınıfı bilgisi bulunamadı.";
                    response.Errors.Add("Geçersiz Q sınıfı seçimi.");
                    return response;
                }

                dergiKatsayi = qSinifi.Katsayi;
            }
            else
            {
                var indeksKatsayi = await _db.IndeksKatsayilari.AsNoTracking()
                    .FirstOrDefaultAsync(ik => ik.IndeksId == indeks.Id);

                if (indeksKatsayi == null)
                {
                    response.Message = "İndeks katsayısı tanımlanmamış.";
                    response.Errors.Add("Veritabanında katsayı bulunamadı.");
                    return response;
                }

                dergiKatsayi = indeksKatsayi.Katsayi;
            }

            var nitelik = await _db.Nitelikler.AsNoTracking()
                .FirstOrDefaultAsync(n => n.Id == request.Id);

            if (nitelik == null)
            {
                response.Message = "Nitelik bulunamadı.";
                response.Errors.Add("Geçersiz nitelik seçimi.");
                return response;
            }

            var unvan = await _db.Unvanlar.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.UnvanId);

            if (unvan == null)
            {
                response.Message = "Unvan bulunamadı.";
                response.Errors.Add("Geçersiz unvan seçimi.");
                return response;
            }

            var kategoriKatsayi = dergiKatsayi * nitelik.Katsayi;
            var katkiOrani = CalculateKatkiOrani(request.YazarSayisi, request.YazarSirasi);

            var temelPuan = await ResolveTemelPuanAsync(request);
            var toplamPuan = Math.Round(temelPuan * unvan.Katsayi * kategoriKatsayi * katkiOrani, 2, MidpointRounding.AwayFromZero);
            var basvuruDurumu = toplamPuan >= 30m;

            response.Success = true;
            response.Puan = toplamPuan;
            response.TemelPuan = temelPuan;
            response.KategoriKatsayi = Math.Round(kategoriKatsayi, 4);
            response.KatkiOrani = Math.Round(katkiOrani, 4);
            response.Basvurabilir = basvuruDurumu;
            response.Message = basvuruDurumu
                ? "Tebrikler, akademik teşvik başvuru puan şartını sağladınız."
                : "Toplam puanınız 30'un altında olduğu için başvuru yapamazsınız.";

            return response;
        }

        private static bool RequiresQClass(string indeksAdi)
        {
            if (string.IsNullOrWhiteSpace(indeksAdi))
            {
                return false;
            }

            return indeksAdi.Equals("SCI", StringComparison.OrdinalIgnoreCase)
                || indeksAdi.Equals("SSCI", StringComparison.OrdinalIgnoreCase)
                || indeksAdi.Equals("AHCI", StringComparison.OrdinalIgnoreCase);
        }

        private static decimal CalculateKatkiOrani(int yazarSayisi, int yazarSirasi)
        {
            if (yazarSirasi == 1)
                return 1m;

            if (yazarSirasi == 2)
                return 0.75m;

            if (yazarSirasi == 3)
                return 0.50m;

            return 1m / yazarSayisi;
        }

        private async Task<decimal> ResolveTemelPuanAsync(MakaleCalculationRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.FaaliyetTuru))
            {
                var faaliyetTur = await _db.FaaliyetTurleri
                    .Include(ft => ft.FaaliyetKategori)
                    .AsNoTracking()
                    .Where(ft => ft.TurAdi == request.FaaliyetTuru)
                    .OrderBy(ft => ft.Id)
                    .FirstOrDefaultAsync();

                if (faaliyetTur?.FaaliyetKategori?.MaksimumPuan > 0)
                {
                    return faaliyetTur.FaaliyetKategori.MaksimumPuan;
                }
            }

            return 30m;
        }

        public async Task<decimal> HesaplaYoksisSatirPuaniAsync(string panelTur, string birlesikMetin, int? yayinYili, int unvanId)
        {
            var unvan = await _db.Unvanlar.AsNoTracking().FirstOrDefaultAsync(u => u.Id == unvanId);
            if (unvan == null) return 0m;

            var tur = (panelTur ?? "").Trim();
            if (tur.Equals("Makale", StringComparison.OrdinalIgnoreCase))
                return await HesaplaYoksisMakalePuaniAsync(birlesikMetin, yayinYili, unvan.Katsayi, unvanId);

            var temel = await ResolveTemelPuanForYoksisPanelTurAsync(tur);
            return Math.Round(temel * unvan.Katsayi, 2, MidpointRounding.AwayFromZero);
        }

        private async Task<decimal> ResolveTemelPuanForYoksisPanelTurAsync(string panelTur)
        {
            var ft = await _db.FaaliyetTurleri
                .Include(x => x.FaaliyetKategori)
                .AsNoTracking()
                .Where(x => x.TurAdi == panelTur || x.TurAdi.Contains(panelTur))
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync();

            if (ft?.FaaliyetKategori != null && ft.FaaliyetKategori.MaksimumPuan > 0)
                return ft.FaaliyetKategori.MaksimumPuan;

            return GetBasePoint(panelTur);
        }

        private async Task<decimal> HesaplaYoksisMakalePuaniAsync(string birlesikMetin, int? yayinYili, decimal unvanKatsayi, int unvanId)
        {
            var d = (birlesikMetin ?? "").ToUpperInvariant();
            var nowY = DateTime.UtcNow.Year;
            var yil = yayinYili ?? nowY;
            if (yil < 1990) yil = 1990;
            if (yil > nowY + 1) yil = nowY + 1;

            var indeksler = await _db.Indeksler.AsNoTracking().ToListAsync();
            var indeks = CozYoksisMakaleIndeksi(d, indeksler);
            if (indeks == null) return 0m;

            int? qSinifiId = null;
            var qNo = YoksisQNumarasi(d);
            if (RequiresQClass(indeks.IndeksAdi))
            {
                var qEtiket = $"Q{qNo ?? 4}";
                var qRow = await _db.QSiniflari.AsNoTracking()
                    .FirstOrDefaultAsync(q => q.IndeksId == indeks.Id && q.QSinifiAdi == qEtiket);
                qSinifiId = qRow?.Id;
                if (!qSinifiId.HasValue)
                {
                    var yedek = await _db.QSiniflari.AsNoTracking()
                        .Where(q => q.IndeksId == indeks.Id && q.QSinifiAdi == "Q4")
                        .Select(q => (int?)q.Id)
                        .FirstOrDefaultAsync();
                    qSinifiId = yedek;
                }
                if (!qSinifiId.HasValue) return 0m;
            }

            var nitelikler = await _db.Nitelikler.AsNoTracking().ToListAsync();
            var nitelik = CozYoksisNitelik(d, nitelikler);
            if (nitelik == null) return 0m;

            decimal dergiKatsayi;
            if (RequiresQClass(indeks.IndeksAdi))
            {
                var qSinifi = await _db.QSiniflari.AsNoTracking()
                    .FirstOrDefaultAsync(q => q.Id == qSinifiId && q.IndeksId == indeks.Id);
                if (qSinifi == null) return 0m;
                dergiKatsayi = qSinifi.Katsayi;
            }
            else
            {
                var ik = await _db.IndeksKatsayilari.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.IndeksId == indeks.Id);
                if (ik == null) return 0m;
                dergiKatsayi = ik.Katsayi;
            }

            var makaleTurAdi = await _db.FaaliyetTurleri.AsNoTracking()
                .Where(ft => ft.TurAdi.Contains("Makale") || ft.TurAdi == "yayin")
                .OrderBy(ft => ft.Id)
                .Select(ft => ft.TurAdi)
                .FirstOrDefaultAsync() ?? "Makale";

            var temelReq = new MakaleCalculationRequest
            {
                FaaliyetTuru = makaleTurAdi,
                YayinYili = yil,
                IndeksId = indeks.Id,
                QSinifiId = qSinifiId,
                Id = nitelik.Id,
                YazarSayisi = 1,
                YazarSirasi = 1,
                UnvanId = unvanId
            };
            var temelPuan = await ResolveTemelPuanAsync(temelReq);
            var kategoriKatsayi = dergiKatsayi * nitelik.Katsayi;
            var katkiOrani = CalculateKatkiOrani(1, 1);
            return Math.Round(temelPuan * unvanKatsayi * kategoriKatsayi * katkiOrani, 2, MidpointRounding.AwayFromZero);
        }

        private static Indeks? CozYoksisMakaleIndeksi(string d, List<Indeks> indeksler)
        {
            static string NormAd(string s) =>
                (s ?? "").Replace("İ", "I", StringComparison.Ordinal).ToUpperInvariant();

            Indeks? Bul(string ad) =>
                indeksler.FirstOrDefault(i => NormAd(i.IndeksAdi) == NormAd(ad));

            bool qVar = Regex.IsMatch(d, @"\bQ[1-4]\b", RegexOptions.IgnoreCase);

            if (qVar || d.Contains("SSCI"))
            {
                if (d.Contains("SSCI")) return Bul("SSCI");
                if (d.Contains("AHCI")) return Bul("AHCI");
                return Bul("SCI");
            }

            if (d.Contains("AHCI") && !d.Contains("SSCI")) return Bul("AHCI");
            if (d.Contains("SCI-EXPANDED") || d.Contains("SCI-E") || d.Contains("SCIE")) return Bul("SCI");
            if (d.Contains("ULAKBİM") || d.Contains("ULAKBIM") || d.Contains("TR DİZİN") || d.Contains("TR DIZIN"))
                return Bul("ULAKBİM");
            if (d.Contains("ALAN") && d.Contains("İNDEKS")) return Bul("Alan Indeksi");
            if (d.Contains("ALAN INDEKSI")) return Bul("Alan Indeksi");
            if (d.Contains("ESCI") || d.Contains("SCOPUS")) return Bul("Diger");
            return Bul("Diger");
        }

        private static int? YoksisQNumarasi(string d)
        {
            var m = Regex.Match(d, @"\bQ([1-4])\b", RegexOptions.IgnoreCase);
            if (!m.Success) return null;
            return int.Parse(m.Groups[1].Value);
        }

        private static Nitelik? CozYoksisNitelik(string d, List<Nitelik> nitelikler)
        {
            if (d.Contains("ULUSLARARASI", StringComparison.OrdinalIgnoreCase)
                || d.Contains("INTERNATIONAL", StringComparison.OrdinalIgnoreCase))
                return nitelikler.FirstOrDefault(n => n.NitelikAdi.Contains("Uluslararası", StringComparison.OrdinalIgnoreCase))
                    ?? nitelikler.FirstOrDefault();

            if (d.Contains("ULUSAL", StringComparison.OrdinalIgnoreCase))
                return nitelikler.FirstOrDefault(n => n.NitelikAdi.Contains("Ulusal", StringComparison.OrdinalIgnoreCase))
                    ?? nitelikler.FirstOrDefault();

            return nitelikler.FirstOrDefault(n => n.NitelikAdi.Contains("Uluslararası", StringComparison.OrdinalIgnoreCase))
                ?? nitelikler.FirstOrDefault();
        }
    }
}