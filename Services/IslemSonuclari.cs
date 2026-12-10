using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    // Hatanın türü; API bunu 400, 404 veya 409'a çevirir
    public enum HataTuru { Yok, GecersizIstek, Bulunamadi, Cakisma }

    // record: yalnızca veri taşıyan kısa sınıf tanımı
    public record IslemSonucu(bool Basarili, string Mesaj, HataTuru Tur = HataTuru.Yok);

    public record UygunSaatSonucu(bool Basarili, string Mesaj, List<UygunSaatSlotDto> Saatler, HataTuru Tur = HataTuru.Yok);
}