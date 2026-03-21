using System.ComponentModel.DataAnnotations;

namespace RandevuSistemi.Web.Models
{
    public class Academician
    {
        public int Id { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        public string Ad { get; set; }

        [Display(Name = "Akademik Unvan")]
        [Required(ErrorMessage = "Lütfen bir unvan seçiniz.")]
        public string Unvan { get; set; }

        [Display(Name = "Bölüm / Fakülte")]
        [Required(ErrorMessage = "Bölüm bilgisi girilmesi zorunludur.")]
        public string Bolum { get; set; }

        [Display(Name = "Kurumsal E-Posta")]
        [Required(ErrorMessage = "E-Posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; }

        [Display(Name = "Giriş Şifresi")]
        [Required(ErrorMessage = "Şifre alanı boş bırakılamaz.")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 haneli olmalıdır.")]
        public string Sifre { get; set; }

        // 🆕 YENİ EKLENEN ALAN: Profil Resmi Dosya Yolu
        [Display(Name = "Profil Fotoğrafı")]
        public string? ProfilResmi { get; set; }
    }
}