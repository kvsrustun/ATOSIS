using System.Threading.Tasks;
using ATOSIS.Models;

namespace ATOSIS.Services
{
    public interface IBildirimService
    {
        Task BildirBasvuruOlusturulduAsync(Basvuru basvuru);
        Task BildirBirimKomisyonSonucAsync(Basvuru basvuru, int durumId);
        Task BildirAtddikSonucAsync(Basvuru basvuru, int durumId);
        Task BildirAtddikYeniBasvuruAsync(Basvuru basvuru);
        Task BildirRevizeTamamlandiAsync(Basvuru basvuru, bool atddikRevize);
        Task BildirItirazGeldiAsync(Basvuru basvuru);
    }
}
