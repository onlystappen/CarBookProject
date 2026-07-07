using Microsoft.AspNetCore.Mvc;
using UdemyCarBook.WebUI.Dtos;
using UdemyCarBook.WebUI.Services;

namespace UdemyCarBook.WebUI.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;
        private readonly IFooterAdressService _footerAdressService;

        public ContactController(IContactService contactService, IFooterAdressService footerAdressService)
        {
            _contactService = contactService;
            _footerAdressService = footerAdressService;
        }

        public async Task<IActionResult> Index()
        {
            var addresses = await _footerAdressService.GetAllAsync();
            ViewBag.Address = addresses.FirstOrDefault();
            return View(new ContactCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactCreateDto model)
        {
            if (!ModelState.IsValid)
            {
                var addresses = await _footerAdressService.GetAllAsync();
                ViewBag.Address = addresses.FirstOrDefault();
                return View(model);
            }

            model.SendDate = DateTime.Now;
            var success = await _contactService.CreateAsync(model);
            TempData["ContactResult"] = success
                ? "Mesajınız başarıyla gönderildi. En kısa sürede size dönüş yapacağız."
                : "Mesajınız gönderilirken bir hata oluştu. Lütfen daha sonra tekrar deneyin.";
            TempData["ContactSuccess"] = success;

            return RedirectToAction("Index");
        }
    }
}
