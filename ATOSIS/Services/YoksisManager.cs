using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ATOSIS.Models.Dtos;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;

namespace ATOSIS.Services
{
    public interface IYoksisService
    {
        Task<YoksisScrapingResult> YoksisVerileriniGetirAsync(
            string adSoyad,
            string universiteName,
            int unvanId);
    }

    public class YoksisScrapingResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public List<YoksisFaaliyetDto> Faaliyetler { get; set; } = new();
        public string? ArastirmaciAdi { get; set; }
    }

    public class YoksisManager : IYoksisService
    {
        private readonly ILogger<YoksisManager> _logger;
        private readonly IAcademicPointService _academic;
        private const string BASE_URL = "https://akademik.yok.gov.tr/AkademikArama";

        public YoksisManager(ILogger<YoksisManager> logger, IAcademicPointService academic)
        {
            _logger = logger;
            _academic = academic;
        }

        private static string Norm(string s) => s
            .Replace('ğ', 'g').Replace('Ğ', 'G')
            .Replace('ü', 'u').Replace('Ü', 'U')
            .Replace('ş', 's').Replace('Ş', 'S')
            .Replace('ı', 'i').Replace('İ', 'i')
            .Replace('ö', 'o').Replace('Ö', 'O')
            .Replace('ç', 'c').Replace('Ç', 'C')
            .ToUpperInvariant();

        private static string StripTags(string html)
        {
            return Regex.Replace(html, "<[^>]+>", " ")
                        .Replace("&nbsp;", " ")
                        .Replace("&amp;", "&")
                        .Replace("&lt;", "<")
                        .Replace("&gt;", ">")
                        .Replace("&#39;", "'");
        }

        public async Task<YoksisScrapingResult> YoksisVerileriniGetirAsync(
            string adSoyad,
            string universiteName,
            int unvanId)
        {
            var result = new YoksisScrapingResult();
            try
            {
                var playwright = await Playwright.CreateAsync();
                await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = true,
                    Args = new[]
                    {
                        "--no-sandbox",
                        "--disable-blink-features=AutomationControlled"
                    }
                });

                var context = await browser.NewContextAsync(new BrowserNewContextOptions
                {
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36",
                    ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
                });

                var page = await context.NewPageAsync();

                _logger.LogInformation("YÖK Akademik açılıyor...");
                await page.GotoAsync($"{BASE_URL}/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

                _logger.LogInformation("Arama yapılıyor: {isim}", adSoyad);
                await page.FillAsync("input[name='aramaTerim']", adSoyad);
                await page.Keyboard.PressAsync("Enter");

                // Arama yaptıktan sonra kategori linkinin gelmesini bekle (Süreyi 20 saniye yapıp seçiciyi güncelledik)
                await page.WaitForSelectorAsync("a:has-text('Akademisyenler')", new PageWaitForSelectorOptions { Timeout = 30000 });

                var akademisyenKutusu = page.Locator("a:has-text('Akademisyenler')");
                if (await akademisyenKutusu.CountAsync() > 0)
                    await akademisyenKutusu.First.ClickAsync();
                else
                    await page.ClickAsync("a:has-text('Akademisyenler')");

                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await page.WaitForSelectorAsync("#authorlistTb", new PageWaitForSelectorOptions { Timeout = 10000 });

                var rows = page.Locator("#authorlistTb tbody tr");
                int rowCount = await rows.CountAsync();
                bool kisiBulundu = false;

                for (int i = 0; i < rowCount; i++)
                {
                    var row = rows.Nth(i);
                    var rowText = await row.InnerTextAsync();

                    if (Norm(rowText).Contains(Norm(adSoyad)) && Norm(rowText).Contains(Norm(universiteName)))
                    {
                        _logger.LogInformation("Kişi bulundu, profil linkine tıklanıyor...");
                        var profileLink = row.Locator("a[href*='authorId']").First;
                        await profileLink.ClickAsync();
                        kisiBulundu = true;
                        break;
                    }
                }

                if (!kisiBulundu)
                {
                    result.Success = false;
                    result.ErrorMessage = $"'{adSoyad}' için {universiteName} kaydı sonuç listesinde bulunamadı.";
                    await browser.CloseAsync();
                    return result;
                }

                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await page.WaitForTimeoutAsync(2000);

                var content = await page.ContentAsync();
                if (content.Contains("Blocked") || content.Contains("Access Denied"))
                {
                    result.Success = false;
                    result.ErrorMessage = "YÖK Güvenlik duvarına takıldık. İşlem yavaşlatılmalı.";
                    return result;
                }

                result.ArastirmaciAdi = (await page.Locator("h4 a").First.InnerTextAsync()).Trim();

                var faaliyetler = new List<YoksisFaaliyetDto>();

                var menuTanimlari = new[]
                {
                    ("articleMenu", "Makale"),
                    ("proceedingMenu", "Bildiri"),
                    ("projectMenu", "Proje"),
                    ("patentMenu", "Patent"),
                    ("bookMenu", "Kitap")
                };

                foreach (var (menuId, tur) in menuTanimlari)
                {
                    try
                    {
                        var menuLink = page.Locator($"li#{menuId} a");
                        if (await menuLink.CountAsync() > 0)
                        {
                            _logger.LogInformation("{tur} sekmesi yükleniyor...", tur);
                            await menuLink.ClickAsync();
                            await page.WaitForTimeoutAsync(1500);

                            var tableHtml = await page.ContentAsync();
                            var items = await ParseFaaliyetlerAsync(tableHtml, tur, unvanId);
                            faaliyetler.AddRange(items);
                            _logger.LogInformation("{tur}: {count} adet çekildi.", tur, items.Count);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "{tur} çekilirken hata: {msg}", tur, ex.Message);
                    }
                }

                result.Faaliyetler = faaliyetler;
                result.Success = true;
                await browser.CloseAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "YÖK Akademik scraping hatası");
                result.Success = false;
                result.ErrorMessage = $"Hata: {ex.Message}";
            }

            return result;
        }

        private async Task<List<YoksisFaaliyetDto>> ParseFaaliyetlerAsync(string html, string tur, int unvanId)
        {
            var items = new List<YoksisFaaliyetDto>();
            var seen = new HashSet<string>();

            var titleMatches = Regex.Matches(html,
                @"<span[^>]*class=""[^""]*baslika[^""]*""[^>]*>(.*?)</span>",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);

            foreach (Match m in titleMatches)
            {
                var rawTitle = StripTags(m.Groups[1].Value).Trim();
                if (string.IsNullOrWhiteSpace(rawTitle) || rawTitle.Length < 5) continue;

                var titleKey = rawTitle.ToLowerInvariant();
                if (seen.Contains(titleKey)) continue;
                seen.Add(titleKey);

                int trStart = html.LastIndexOf("<tr", m.Index, StringComparison.OrdinalIgnoreCase);
                int trEnd = html.IndexOf("</tr>", m.Index, StringComparison.OrdinalIgnoreCase);

                string rowHtml = (trStart >= 0 && trEnd > trStart)
                    ? html.Substring(trStart, trEnd - trStart)
                    : "";

                var rowText = StripTags(rowHtml);

                var yilMatch = Regex.Match(rowText, @"\b(19|20)\d{2}\b");
                int? yil = null;
                if (yilMatch.Success && int.TryParse(yilMatch.Value, out var yi))
                    yil = yi;

                var labelMatches = Regex.Matches(rowHtml,
                    @"<span[^>]*class=""[^""]*label[^""]*""[^>]*>(.*?)</span>",
                    RegexOptions.Singleline | RegexOptions.IgnoreCase);

                var etiketler = new List<string>();
                foreach (Match lm in labelMatches)
                {
                    var etiket = StripTags(lm.Groups[1].Value).Trim();
                    if (!string.IsNullOrWhiteSpace(etiket))
                        etiketler.Add(etiket);
                }

                var detay = string.Join(" | ", etiketler);
                var birlesik = detay + " " + rowText;
                var puan = await _academic.HesaplaYoksisSatirPuaniAsync(tur, birlesik, yil, unvanId);

                items.Add(new YoksisFaaliyetDto
                {
                    Tur = tur,
                    Ad = rawTitle,
                    Tarih = yilMatch.Success ? yilMatch.Value : "",
                    Detay = detay,
                    Puan = puan
                });
            }

            return items;
        }
    }
}
