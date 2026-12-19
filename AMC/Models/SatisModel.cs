public class SatisModel
{
    public int SatisId { get; set; }
    public int KullaniciId { get; set; }
    public string MenuAdi { get; set; }
    public decimal ToplamMaliyet { get; set; }
    public decimal SatisFiyati { get; set; }
    public int Adet { get; set; }
    public decimal ToplamSatisFiyati { get; set; }
    public decimal ToplamMaliyetSatis { get; set; }
    public decimal KarZarar { get; set; }
    public decimal KarZararOrani { get; set; }
    public string SatisAy { get; set; }  // Aylık satış tarihi
    public int ToplamAdet { get; set; }  // Aylık toplam satılan ürün adedi
    public decimal ToplamSatisAy { get; set; }  // Aylık toplam satış
    public decimal ToplamMaliyetAy { get; set; }  // Aylık toplam maliyet
    public decimal KarZararAy { get; set; }  // Aylık kar-zarar
}
