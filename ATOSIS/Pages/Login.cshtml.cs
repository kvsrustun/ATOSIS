using ATOSIS.Data;
using ATOSIS.Extensions;
using ATOSIS.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ATOSIS.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly ILogService _logService;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(AppDbContext context, ILogger<LoginModel> logger, ILogService logService)
        {
            _context = context;
            _logger = logger;
            _logService = logService;
        }

        [BindProperty]
        [Required(ErrorMessage = "Kullanıcı adı gereklidir")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Şifre gereklidir")]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            if (User.Identity.IsAuthenticated)
            {
                Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                Response.Headers["Pragma"] = "no-cache";
                Response.Headers["Expires"] = "0";

                return RedirectToPage("/Index");
            }

            return Page();
        }

        private async Task<IActionResult> FinalizeLogin(int userId, string fullEmail, int selectedRolId = 0, string selectedRolAdi = "")
        {
            var user = await _context.Kullanicilar
                .Include(u => u.Unvan)
                .Include(u => u.Fakultesi)
                .Include(u => u.Bolum)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                ErrorMessage = "Kullanıcı bilgileri bulunamadı.";
                return Page();
            }

            user.SonGiris = DateTime.Now;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Kullanıcı giriş yaptı: {Email}. Rol: {Rol}", fullEmail, selectedRolAdi == "" ? "Tek Rol" : selectedRolAdi);

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Ad + " " + user.Soyad);
            HttpContext.Session.SetString("UserUnvan", user.Unvan?.UnvanAdi ?? "");
            HttpContext.Session.SetInt32("FakultesiId", user.FakultesiId ?? 0);
            HttpContext.Session.SetInt32("BolumId", user.BolumId ?? 0);

            if (selectedRolId > 0)
            {
                HttpContext.Session.SetInt32("SelectedRolId", selectedRolId);
                HttpContext.Session.SetString("SelectedRolAdi", selectedRolAdi);
            }

            // GİRİŞ LOGU (Çıkış logu gibi detaylı rol bilgisi içerir)
            string logMesaj = string.IsNullOrEmpty(selectedRolAdi)
                ? "Kullanıcı sisteme giriş yaptı."
                : $"Kullanıcı '{selectedRolAdi}' rolü ile sisteme giriş yaptı.";

            await _logService.LogYazAsync(user.Id, "GIRIS_BASARILI", logMesaj);

            await HttpContext.Session.CommitAsync();

            TempData["FreshLoginDashboard"] = true;

            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            string redirectUrl = Url.Page("/Index");

            return Content($@"
                <html>
                    <head>
                        <meta http-equiv='refresh' content='0;url={redirectUrl}'>
                    </head>
                    <body>
                        <script type='text/javascript'>
                            window.history.replaceState(null, '', '{redirectUrl}');
                            window.location.replace('{redirectUrl}'); 
                        </script>
                    </body>
                </html>", "text/html");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _logger.LogInformation("=== Login OnPost BAŞLADI ===");

            if (!ModelState.IsValid)
                return Page();

            try
            {
                string input = Email.Trim();
                string fullEmail = input;

                if (!input.Contains("@"))
                {
                    fullEmail = input + "@giresun.edu.tr";
                }

                var user = await _context.Kullanicilar
                    .FirstOrDefaultAsync(u => u.Email == fullEmail && u.Aktif);

                if (user == null || user.SifreHash != Password)
                {
                    // HATALI GİRİŞ DENEMESİ LOGU
                    await _logService.LogYazAsync(null, "GIRIS_HATALI", $"Hatalı giriş denemesi: {fullEmail}");

                    ErrorMessage = "Kullanıcı adı veya şifre hatalı.";
                    return Page();
                }

                _logger.LogInformation("Kullanıcı bulundu: {Email} (ID: {UserId})", fullEmail, user.Id);

                var userRoles = await _context.Kullanici_Roller
                    .Where(kr => kr.KullaniciId == user.Id)
                    .Include(kr => kr.Rol)
                    .Select(kr => new { kr.RolId, RolAdi = kr.Rol.RolAdi })
                    .ToListAsync();

                if (userRoles.Count == 0)
                {
                    ErrorMessage = "Kullanıcınız için atanmış aktif bir rol bulunmamaktadır.";
                    return Page();
                }

                if (userRoles.Count == 1)
                {
                    return await FinalizeLogin(user.Id, fullEmail, userRoles[0].RolId, userRoles[0].RolAdi);
                }
                else
                {
                    TempData["UserId"] = user.Id;
                    TempData["UserEmail"] = fullEmail;

                    var rolesData = userRoles.Select(r => new { r.RolId, r.RolAdi }).ToList();
                    TempData.SetObject("UserRoles", rolesData);

                    return RedirectToPage("/SelectRole");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Giriş sırasında hata oluştu.");
                ErrorMessage = "Giriş yaparken bir hata oluştu. Lütfen tekrar deneyiniz.";
                return Page();
            }
        }
    }
}