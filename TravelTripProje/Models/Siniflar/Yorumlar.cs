using System.ComponentModel.DataAnnotations;

namespace TravelTripProje.Models.Siniflar
{
    public class Yorumlar
    {
        [Key]
        public int ID { get; set; }
        public string KullaniciAdi { get; set; }
        public string Mail { get; set; }
        public string Yorum { get; set; }
       
        public Blog Blog { get; set; } //blog tablosundan gelecek Değerleri tutar.bir yorum bir bloga aittir.

    }
}