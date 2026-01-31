using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Models;
using ProjectManagement.Repository.Base;

namespace ProjectManagement.Controllers
{
    [Authorize(Roles ="Admin")]
    public class ApplicationUsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork myunit;

        public ApplicationUsersController(UserManager<ApplicationUser> userManager, IUnitOfWork _myunint)
        {
            _userManager = userManager;
            myunit = _myunint;
        }
        public IActionResult Index()
        {

            return View(myunit.ApplicationUserRepo.GetAll());
        }
        public IActionResult Delete(string id)
        {

            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = myunit.ApplicationUserRepo.GetBySId(id);
            if (user == null) return NotFound();

            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            var user = myunit.ApplicationUserRepo.GetBySId(id);
            if (user == null) return NotFound();

            var tasks = myunit.TaskItemRepo.GetAll().Where(k => k.userId == id).ToList();

            foreach(var task in tasks)
            {
                task.userId = "f47ac10b-58cc-4372-a567-0e02b2c3d479";
                
                task.user = null;
            }
            myunit.ApplicationUserRepo.Remove(user);
            myunit.Commit();
            TempData["SuccessData"] = "User Has been Deleted successfully";
            return RedirectToAction("Index");

        }
    }
}
