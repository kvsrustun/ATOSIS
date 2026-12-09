using ATOSIS.Data;
using ATOSIS.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace ATOSIS.Services
{
    public interface ILogService
    {
        Task LogYazAsync(int? kullaniciId, string islem, string detay, string tablo = null, int? kayitId = null);
    }

    public class LogService : ILogService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpAccessor;

        public LogService(AppDbContext context, IHttpContextAccessor httpAccessor)
        {
            _context = context;
            _httpAccessor = httpAccessor;
        }

        public async Task LogYazAsync(int? kullaniciId, string islem, string detay, string tablo = null, int? kayitId = null)
        {
            var log = new SistemLog
            {
                KullaniciId = kullaniciId,
                Islem = islem,
                Detay = detay,
                TabloAdi = tablo,
                KayitId = kayitId,
                Tarih = DateTime.Now,
                IpAdresi = _httpAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString()
            };

            _context.SistemLoglari.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}