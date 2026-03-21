using Microsoft.AspNetCore.Mvc;
using RandevuSistemi.Web.Data;
using RandevuSistemi.Web.Models;
using Microsoft.AspNetCore.Authorization;
using RandevuSistemi.Web.Helpers;

namespace RandevuSistemi.Web.Controllers
{
    // Sadece Admin yönetebilir!
    [Authorize(Roles = "Admin")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. LİSTELEME
        public IActionResult Index()
        {
            return View(_context.Students.ToList());
        }

        // 2. EKLEME (Sayfayı Açma)
        public IActionResult Create()
        {
            return View();
        }

        // 2. EKLEME (Kaydetme İşlemi)
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                // Şifreyi hashle
                student.Sifre = Hasher.Do(student.Sifre);

                _context.Students.Add(student);
                _context.SaveChanges();
                TempData["Basari"] = "Öğrenci başarıyla eklendi. ✅";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // 3. DÜZENLEME (Sayfayı Açma)
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var student = _context.Students.Find(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // 3. DÜZENLEME (Güncelleme İşlemi)
        [HttpPost]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Şifreyi hashle (Admin tekrar girmelidir)
                student.Sifre = Hasher.Do(student.Sifre);

                _context.Update(student);
                _context.SaveChanges();
                TempData["Basari"] = "Öğrenci bilgileri güncellendi. ✅";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // 4. SİLME (DÜZELTİLEN KISIM) 🛠️
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = _context.Students.Find(id);
            if (student != null)
            {
                // ⚠️ KRİTİK ADIM: Önce öğrencinin randevularını boşa çıkar!
                var randevular = _context.Appointments.Where(a => a.StudentId == id).ToList();

                foreach (var randevu in randevular)
                {
                    randevu.StudentId = null;   // Öğrenci bağını kopar
                    randevu.IsAvailable = true; // Randevuyu tekrar boşa çıkar
                }

                // Şimdi öğrenciyi güvenle silebiliriz
                _context.Students.Remove(student);
                _context.SaveChanges();

                TempData["Basari"] = "Öğrenci silindi ve randevuları boşa çıkarıldı. 🗑️";
            }
            else
            {
                TempData["Hata"] = "Öğrenci bulunamadı.";
            }

            return RedirectToAction("Index");
        }
    }
}