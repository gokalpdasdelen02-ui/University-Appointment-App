using System.ComponentModel.DataAnnotations;

namespace RandevuSistemi.Web.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Lütfen adınızı giriniz.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string Ad { get; set; }

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Lütfen soyadınızı giriniz.")]
        public string Soyad { get; set; }

        public string AdSoyad
        {
            get
            {
                return Ad + " " + Soyad;
            }
        }

        [Display(Name = "Öğrenci Numarası")]
        [Required(ErrorMessage = "Öğrenci numarası boş bırakılamaz.")]
        public string OgrenciNo { get; set; }

        [Display(Name = "Bölüm")]
        public string Bolum { get; set; }

        [Display(Name = "E-Posta Adresi")]
        [Required(ErrorMessage = "E-Posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta formatı giriniz.")]
        public string Email { get; set; }

        [Display(Name = "Şifre")]
        [Required(ErrorMessage = "Şifre belirlemeniz gerekmektedir.")]
        [MinLength(6, ErrorMessage = "Şifreniz en az 6 karakter olmalıdır.")]
        public string Sifre { get; set; }

        // 🆕 YENİ EKLENEN ALAN: Profil Resmi Dosya Yolu
        [Display(Name = "Profil Fotoğrafı")]
        public string? ProfilResmi { get; set; }
    }
}