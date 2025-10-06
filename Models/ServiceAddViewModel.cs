using System.ComponentModel.DataAnnotations;

namespace AgriculturePresentetion.Models
{
    public class ServiceAddViewModel
    {
        [Display(Name ="Başlık")]
        [Required(ErrorMessage ="Başlık Boş geçilemez")]
        public string ServiceTitle { get; set; }

        [Display(Name ="Görsel")]
        [Required(ErrorMessage = "Görsel Boş geçilemez")]
        public string ServiceImage { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama Boş geçilemez")]
        public string ServiceDescription { get; set; }
    }
}
