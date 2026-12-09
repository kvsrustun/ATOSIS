using ATOSIS.Models.Dtos;

namespace ATOSIS.Services
{
    public interface IAcademicPointService
    {
        decimal GetBasePoint(string faaliyetTuru); 
        Task<MakaleLookupDto> GetMakaleLookupsAsync();
        Task<MakaleCalculationResponse> HesaplaMakaleAsync(MakaleCalculationRequest request);
        /// <summary>YÖKSİS satırı için veritabanı katsayılarıyla (ünvan, indeks, Q, nitelik, temel puan) tahmini puan.</summary>
        Task<decimal> HesaplaYoksisSatirPuaniAsync(string panelTur, string birlesikMetin, int? yayinYili, int unvanId);
    }
}
