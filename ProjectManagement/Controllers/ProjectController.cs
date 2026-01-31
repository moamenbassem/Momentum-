using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Repository;
using ProjectManagement.Repository.Base;

namespace ProjectManagement.Controllers
{
    [Authorize]
    public class ProjectController : Controller
    {
        protected readonly IUnitOfWork myunit;
        public ProjectController(IUnitOfWork _myunint)
        {
            myunit = _myunint;
        }
        public IActionResult Index()
        {
           
            return View(myunit.PojRepo.GetAll());
        }
        [Authorize(Roles ="Admin")]
        public IActionResult New()
        {
           
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New(Project p)
        {
  
            if (ModelState.IsValid)
            {
                myunit.PojRepo.Add(p);
                myunit.Commit();
                TempData["SuccessData"] = "Project Has been added successfully";
                return RedirectToAction("index");
            }
            else
            {
                return View(p);
            }

                
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {

           
            return View(myunit.PojRepo.GetById(id));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Project p)
        {
  
            if (ModelState.IsValid)
            {
                myunit.PojRepo.Update(p);
                myunit.Commit();
                TempData["SuccessData"] = "Project Has been edited successfully";
                return RedirectToAction("index");
            }
            else
            {
                return View(p);
            }    
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {

           
            return View(myunit.PojRepo.GetById(id));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult Deleteconfirmed(int id)
        {
            var project = myunit.PojRepo.GetById(id);
            if (project.taskItems != null && project.taskItems.Any())
            {
                myunit.TaskItemRepo.RemoveList(project.taskItems);
            }
            myunit.PojRepo.Remove(project);
            myunit.Commit();
            TempData["SuccessData"] = "Project Has been Deleted successfully";
            return RedirectToAction("index");
  
                
        }
    }
}
