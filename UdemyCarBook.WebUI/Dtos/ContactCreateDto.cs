using System;
using System.ComponentModel.DataAnnotations;

namespace UdemyCarBook.WebUI.Dtos
{
    // POST api/Contacts gövdesine karşılık gelir
    public class ContactCreateDto
    {
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string Name { get; set; }

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Konu alanı zorunludur.")]
        [Display(Name = "Konu")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Mesaj alanı zorunludur.")]
        [Display(Name = "Mesaj")]
        public string Message { get; set; }

        public DateTime SendDate { get; set; } = DateTime.Now;
    }
}
