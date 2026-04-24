namespace ECommerce.Application.Common.Exceptions;

public class BulunamadiException(string varlik, object id)
    : Exception($"{varlik} bulunamadı. Id: {id}");

public class DogrulamaException(IEnumerable<string> hatalar)
    : Exception("Doğrulama hatası oluştu.")
{
    public IEnumerable<string> Hatalar { get; } = hatalar;
}

public class YetkisizErisimException() : Exception("Bu işlem için yetkiniz bulunmamaktadır.");
