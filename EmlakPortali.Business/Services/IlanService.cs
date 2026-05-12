using EmlakPortali.Core.DTOs;
using EmlakPortali.Core.Entities;
using EmlakPortali.Core.Enums;
using EmlakPortali.Core.Interfaces;

namespace EmlakPortali.Business.Services
{
    public class IlanService
    {
        private readonly IIlanRepository _ilanRepo;
        public IlanService(IIlanRepository ilanRepo) { _ilanRepo = ilanRepo; }

        public List<Ilan> TumIlanlariGetir() => _ilanRepo.TumunuGetir();
        public List<Ilan> IlanlariFiltrele(IlanFiltre filtre) => _ilanRepo.Filtrele(filtre);
        public Ilan? IlanDetayGetir(int ilanId) => _ilanRepo.GetirById(ilanId);
        public List<Ilan> KullanicininIlanlari(int kullaniciId) => _ilanRepo.KullanicininIlanlari(kullaniciId);
        public int ToplamAktifIlanSayisi() => _ilanRepo.ToplamIlanSayisi();
        public List<Ilan> SonEklenenIlanlar(int adet = 5) => _ilanRepo.SonEklenenler(adet);
        public void IlanSil(int ilanId) => _ilanRepo.Sil(ilanId);

        public (bool basarili, string mesaj) IlanEkle(Ilan ilan)
        {
            if (string.IsNullOrWhiteSpace(ilan.Baslik))
                return (false, "İlan başlığı boş bırakılamaz.");
            if (ilan.Fiyat <= 0)
                return (false, "Fiyat sıfırdan büyük olmalıdır.");
            if (ilan.MulkTipID <= 0)
                return (false, "Mülk tipi seçilmelidir.");
            if (ilan.IlceID <= 0)
                return (false, "İlçe seçilmelidir.");
            if (ilan.Metrekare <= 0)
                return (false, "Metrekare girilmelidir.");

            ilan.OlusturmaTarihi = DateTime.Now;
            ilan.Durum = IlanDurum.Aktif;
            _ilanRepo.Ekle(ilan);
            return (true, "İlan başarıyla eklendi.");
        }

        public (bool basarili, string mesaj) IlanGuncelle(Ilan ilan)
        {
            if (string.IsNullOrWhiteSpace(ilan.Baslik))
                return (false, "İlan başlığı boş bırakılamaz.");
            if (ilan.Fiyat <= 0)
                return (false, "Fiyat sıfırdan büyük olmalıdır.");
            _ilanRepo.Guncelle(ilan);
            return (true, "İlan başarıyla güncellendi.");
        }

        public (bool basarili, string mesaj) DurumGuncelle(int ilanId, IlanDurum yeniDurum)
        {
            var ilan = _ilanRepo.GetirById(ilanId);
            if (ilan == null) return (false, "İlan bulunamadı.");
            ilan.Durum = yeniDurum;
            _ilanRepo.Guncelle(ilan);
            return (true, $"İlan durumu '{yeniDurum}' olarak güncellendi.");
        }
    }
}
