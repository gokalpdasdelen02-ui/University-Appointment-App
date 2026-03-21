using System;
using System.ComponentModel.DataAnnotations;

namespace RandevuSistemi.Web.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public bool IsAvailable { get; set; }

        // --- DÜZELTME BURADA: İlişki ID'lerini Açıkça Ekliyoruz ---

        // Akademisyen Bağlantısı
        public int? AcademicianId { get; set; }
        public virtual Academician? Academician { get; set; }

        // Öğrenci Bağlantısı
        public int? StudentId { get; set; }
        public virtual Student? Student { get; set; }
    }
}