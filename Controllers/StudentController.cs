using CoreCrude.Models;
using CoreCrude.Repositery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreCrude.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudent _dbcontext;
        public StudentController(IStudent dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public  IActionResult GetDetail()
        {
            
            var list =  _dbcontext.Get();
            return View(list);
        }


        [HttpGet]
        public  ActionResult Edit(int id)
        {
            var student =  _dbcontext.GetByID(id);
            return View(student);
        }
        [HttpPost]
        public  ActionResult Edit(int id, Student obj)
        {
            var student =  _dbcontext.update(id, obj);
           
            return RedirectToAction("GetDetail", student);
        }
        [HttpGet]
        public async Task<ActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Create(Student student)
        {
            _dbcontext.Add(student);
            
            return RedirectToAction("GetDetail");
        }
    }
}
