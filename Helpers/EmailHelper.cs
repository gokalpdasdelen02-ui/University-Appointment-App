using System.Net;
using System.Net.Mail;

namespace RandevuSistemi.Web.Helpers
{
    public static class EmailHelper
    {
        public static void Gonder(string kime, string konu, string icerik)
        {
            // ⚠️ BURALARI KENDİ BİLGİLERİNLE DOLDURMALISIN
            string gonderenMail = "seninmailin@gmail.com";
            string gonderenSifre = "senin_gmail_uygulama_sifren";

            try
            {
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(gonderenMail, gonderenSifre);

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(gonderenMail, "Randevu Sistemi Bildirim");
                mail.To.Add(kime);
                mail.Subject = konu;
                mail.IsBodyHtml = true; // HTML formatında renkli mail atabiliriz
                mail.Body = icerik;

                client.Send(mail);
            }
            catch (Exception ex)
            {
                // Mail gönderilemezse sistem çökmesin, sadece konsola yazsın
                Console.WriteLine("Mail Hatası: " + ex.Message);
            }
        }
    }
}