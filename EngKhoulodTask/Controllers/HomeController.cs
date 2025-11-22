using EngKhoulodTask.Data;
using EngKhoulodTask.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EngKhoulodTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDbcontext _myDbcontext;
        public HomeController(MyDbcontext myDbcontext)
        {
            _myDbcontext= myDbcontext;
        }

        public IActionResult Index()
        {
            var allProjects = _myDbcontext.Projectss.ToList();
            return View(allProjects);
        }

        public IActionResult Details(int id)
        {
            ViewBag.ProjectId = id;
            var tasks = _myDbcontext.Tasks
                .Where(t => t.ProjectId == id)
                .Include(t => t.Project)
                .Include(t => t.Members)
                .ToList();
            return View(tasks);
        }

        public IActionResult MemberData(int ID)
        {
            var checkMember = _myDbcontext.Members.FirstOrDefault(m => m.Id == ID);
            if (checkMember == null) return View();
            return View(checkMember);
        }

     
        public IActionResult Edit(int Id)
        {
            var CheckProject = _myDbcontext.Projectss.FirstOrDefault(m => m.Id == Id);
            if (CheckProject == null) return View();
            return View(CheckProject);
        }

        [HttpPost]
        public IActionResult Edit(Projectt projecttt)
        {
            _myDbcontext.Projectss.Update(projecttt);
            _myDbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int Id)
        {
            var checkDelete = _myDbcontext.Projectss.FirstOrDefault(p => p.Id == Id);
            if (checkDelete == null) return View();
            _myDbcontext.Projectss.Remove(checkDelete);
            _myDbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Projectt project)
        {
            _myDbcontext.Projectss.Add(project);
            _myDbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult CreateTaskK(int Id)
        {
            MyTask myTask = new MyTask();
            myTask.ProjectId = Id; 
            return View(myTask);
        }

        [HttpPost]
        public IActionResult CreateTaskK(MyTask myTask)
        {
            if (ModelState.IsValid)
            {
                
                _myDbcontext.Tasks.Add(myTask);
                _myDbcontext.SaveChanges();

                return RedirectToAction("Details", new { id = myTask.ProjectId });
            }

            return View(myTask);
        }
    }
}
