namespace AMC.Models
{
    public class BarReceteModel
    {
        public IEnumerable<UrunlerModel> Urunler { get; set; }
        public IEnumerable<RecetelerModel> Receteler { get; set; }
    }
}
