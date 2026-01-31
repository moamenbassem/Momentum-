using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectManagement.Data;
using ProjectManagement.Models;
using ProjectManagement.Repository;
using ProjectManagement.Repository.Base;

namespace ProjectManagement.Controllers
{
    [Authorize]
    public class TaskItemsController : Controller
    {
        private readonly IUnitOfWork myunit;
        private readonly UserManager<ApplicationUser> userManager;
        public TaskItemsController(IUnitOfWork _my,UserManager<ApplicationUser> _userManager)
        {
            myunit = _my;
            userManager = _userManager;
        }

        public IActionResult Index()
        {
            var currentUserId = userManager.GetUserId(User);

            // Filter tasks where the userId matches the logged-in user
            var myTasks = myunit.TaskItemRepo.GetAll()
                                .Where(x => x.userId == currentUserId).ToList();
         

            return View(myTasks);
        }

        public IActionResult ProjectTasksIndex(int id)
        {
            var tasks = myunit.TaskItemRepo.GetAll().Where(x => x.projectId == id);

            return View(tasks);
        }

        public IActionResult Edit(int id)
        {

            return View(myunit.TaskItemRepo.GetById(id));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TaskItem t)
        {


            if (ModelState.IsValid)
            {
                myunit.TaskItemRepo.Update(t);
                myunit.Commit();
                TempData["SuccessData"] = "Task Status Has been Updated successfully";
                return RedirectToAction("Index");
            }
            
                return View(t);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult New(int id)
        {
            var p = myunit.PojRepo.GetById(id);
            var t = new TaskItem { project = p, projectId = id };

            var users = myunit.ApplicationUserRepo.GetAll();
            ViewBag.UserList = new SelectList(users, "Id", "FullName");
            return View(t);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New(TaskItem ta)
        {
            // 1. Ensure the ID is 0 so the Database can generate it
            ta.Id = 0;
            // 1. Force navigation properties to null. 
            // This tells EF: "Only look at the projectId and userId integers/strings"
            ta.project = null;
            ta.user = null;

            if (ModelState.IsValid)
            {
                myunit.TaskItemRepo.Add(ta);
                myunit.Commit();
                TempData["SuccessData"] = "Task Has been added successfully";
                return RedirectToAction("ProjectTasksIndex", "TaskItems", new { id = ta.projectId });
            }

            // If we fail, we MUST re-populate the dropdown and project info
            var users = myunit.ApplicationUserRepo.GetAll();
            ViewBag.UserList = new SelectList(users, "Id", "FullName");
            ta.project = myunit.PojRepo.GetById(ta.projectId);

            return View(ta);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {


            return View(myunit.TaskItemRepo.GetById(id));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult Deleteconfirmed(int id)
        {

            myunit.TaskItemRepo.Remove(myunit.TaskItemRepo.GetById(id));
            myunit.Commit();
            TempData["SuccessData"] = "Task Has been Completed successfully";
            return RedirectToAction("Index","Project");
        }
        [Authorize(Roles = "Admin")]
        public IActionResult AdminEdit(int id)
        {

            var users = myunit.ApplicationUserRepo.GetAll();
            ViewBag.UserList = new SelectList(users, "Id", "FullName");
            return View(myunit.TaskItemRepo.GetById(id));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("AdminEdit")]
        public IActionResult AdminEditConfirmed(TaskItem task)
        {
            var t = myunit.TaskItemRepo.GetById(task.Id);
            if (t == null) return NotFound();
            t.Title = task.Title;
            t.Description = task.Description;
            t.userId = task.userId; 

            // Clear navigation to prevent the FK Conflict 
            t.user = null;

            myunit.TaskItemRepo.Update(t);
            myunit.Commit();
            TempData["SuccessData"] = "Task Has been Edited successfully";
            return RedirectToAction("ProjectTasksIndex", new { id = t.projectId });
        }


    }
}

