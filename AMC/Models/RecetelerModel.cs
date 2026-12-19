namespace AMC.Models
{
    public class RecetelerModel
    {
        public int ReceteId { get; set; }
        
        public int MenuId { get; set; }
        public string MenuAdi { get; set; }
        public decimal ToplamMaliyet { get; set; }
        public int UrunId { get; set; }
        public string UrunAdi { get; set; }
        public decimal AlisFiyati { get; set; }
        public int Stok { get; set; }
        public string Kategori { get; set; }
        public decimal ReceteGrami { get; set; }
        
        

    }
        // Hesaplama işlemi
        
    

}
