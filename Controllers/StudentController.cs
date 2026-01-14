using Microsoft.AspNetCore.Mvc;
using CrudWithDapper.Models;
using CrudWithDapper.Repositories;
namespace CrudWithDapper.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _repo;
        public StudentController(IStudentRepository repo)
        {
            _repo = repo; 
        }
        //ReadList
        public IActionResult Index()
        {
            var students = _repo.GetAll();
            return View(students);
        }
        //Get Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        //Get-Post
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if(!ModelState.IsValid) 
                return View(student);
            _repo.Add(student);
            return RedirectToAction(nameof(Index));
        }
        //Edit-get
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _repo.GetById(id);
            return View(student);
        }
        //Edit-Post
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (!ModelState.IsValid)
                return View(student);
            _repo.Update(student);
            return RedirectToAction(nameof(Index));
        }
        //delete
        public IActionResult Delete(int id) {
            _repo.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
