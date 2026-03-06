using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using PeopleManager.Model;
using PeopleManager.Services;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController(
        PersonService personService,
        FunctionService functionService) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var people = personService.Find();
            return View(people);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return CreateEditView("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm]Person person)
        {
            if (!ModelState.IsValid)
            {
                return CreateEditView("Create", person);
            }

            personService.Create(person);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit([FromRoute] int id)
        {
            var person = personService.Get(id);

            return CreateEditView("Edit", person);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute]int id, [FromForm]Person person)
        {
            if (!ModelState.IsValid)
            {
                return CreateEditView("Edit", person);
            }

            personService.Update(id, person);

            return RedirectToAction("Index");
        }

        [AspMvcView]
        private IActionResult CreateEditView([AspMvcView]string viewName, Person? person = null)
        {
            var functions = functionService.Find();
            ViewBag.Functions = functions;
            return View(viewName, person);
        }

        [HttpGet]
        public IActionResult Delete([FromRoute] int id)
        {
            var person = personService.Get(id);
            return View(person);
        }

        [HttpPost("[controller]/Delete/{id:int?}")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            personService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}
