using VeterinerKlinikSistemi.Models.ViewModels;

namespace VeterinerKlinikSistemi.Services
{
    public enum HataTuru { Yok, GecersizIstek, Bulunamadi, Cakisma } // HataTuru, işlemin sonucunun türünü temsil eden bir enum türüdür.

    public record IslemSonucu(bool Basarili, string Mesaj, HataTuru Tur = HataTuru.Yok); // IslemSonucu, bir işlemin sonucunu temsil eden bir kayıt türüdür.

    public record UygunSaatSonucu(bool Basarili, string Mesaj, List<UygunSaatSlotDto> Saatler, HataTuru Tur = HataTuru.Yok); // UygunSaatSonucu, uygun saatlerin sonucunu temsil eden bir kayıt türüdür. Basarili özelliği, işlemin başarılı olup olmadığını belirtir. Mesaj özelliği, işlemin sonucuyla ilgili açıklayıcı bir mesaj içerir. Saatler özelliği, uygun saatleri içerir. Tur özelliği, işlemin sonucunun türünü belirtir ve varsayılan olarak HataTuru.Yok değerini alır.
}