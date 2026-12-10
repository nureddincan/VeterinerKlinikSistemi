namespace VeterinerKlinikSistemi.Models;

// Hata sayfasında gösterilen istek numarası
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
