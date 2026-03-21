using System.ComponentModel.DataAnnotations;

namespace RandevuSistemi.Web.Models
{
    public class Admin
    {
        public int Id { get; set; }

        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "Sistem Yöneticisi";

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Sifre { get; set; }
    }
}