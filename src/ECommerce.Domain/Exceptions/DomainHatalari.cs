namespace ECommerce.Domain.Exceptions;

public class DomainHatasi(string mesaj) : Exception(mesaj);

public class AlanDogrulamaHatasi(string mesaj) : DomainHatasi(mesaj);

public class YetersizStokHatasi(Guid urunId, int istenenAdet, int mevcutAdet)
    : DomainHatasi($"Ürün {urunId} için yeterli stok yok. İstenen: {istenenAdet}, Mevcut: {mevcutAdet}");

public class SiparisIslemHatasi(string mesaj) : DomainHatasi(mesaj);

public class BulunamadiHatasi(string varlik, object id)
    : DomainHatasi($"{varlik} bulunamadı. Id: {id}");
