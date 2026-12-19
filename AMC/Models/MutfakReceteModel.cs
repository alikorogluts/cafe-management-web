namespace AMC.Models
{
    public class MutfakReceteModel
    {
        public IEnumerable<UrunlerModel> Urunler { get; set; }
        public IEnumerable<RecetelerModel> Receteler { get; set; }
    }
}
