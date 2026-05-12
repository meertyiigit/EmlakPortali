using EmlakPortali.Core.DTOs;
using EmlakPortali.Core.Entities;

namespace EmlakPortali.Core.Interfaces
{
    public interface IIlanRepository
    {
        List<Ilan> TumunuGetir();
        List<Ilan> Filtrele(IlanFiltre filtre);
        Ilan? GetirById(int ilanId);
        List<Ilan> KullanicininIlanlari(int kullaniciId);
        void Ekle(Ilan ilan);
        void Guncelle(Ilan ilan);
        void Sil(int ilanId);
        int ToplamIlanSayisi();
        List<Ilan> SonEklenenler(int adet);
    }
}
