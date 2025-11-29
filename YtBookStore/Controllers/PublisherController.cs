using Microsoft.AspNetCore.Mvc;
using YtBookStore.Models.Domain;
using YtBookStore.Repositories.Abstract;

namespace YtBookStore.Controllers
{
    public class PublisherController : Controller
    {
        private readonly IPublisherService service;

        public PublisherController(IPublisherService service)
        {
            this.service = service;
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Publisher model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = service.Add(model);
            if (result)
            {
                TempData["msg"] = "Added Successfully";
                return RedirectToAction(nameof(Add));
            }
            TempData["msg"] = "Error occured on server side";
            return View(model);
        }

        public IActionResult Update(int Id)
        {
            var record = service.FindById(Id);
            return View(record);
        }

        [HttpPost]
        public IActionResult Update(Publisher model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = service.Update(model);
            if (result)
            {
                TempData["msg"] = "Updated Successfully";
                return RedirectToAction("GetAll");//(nameof(Add));  //not chenged
            }
            TempData["msg"] = "Error occured on server side";
            return View(model);
        }
        public IActionResult Delete(int Id)
        {
            var record = service.Delete(Id);
            return RedirectToAction("GetAll");
        }
        public IActionResult Getall()
        {
            var data = service.GetAll();
            return View(data);
        }
    }
}
