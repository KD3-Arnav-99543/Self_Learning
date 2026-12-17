using Microsoft.AspNetCore.Mvc;
using LABMVC.Models;
using Microsoft.EntityFrameworkCore;
namespace LABMVC.Controllers
{
    public class HomeController : Controller
    {
        KdbContext db = new KdbContext();
        public IActionResult Index()
        {
            return View(db.Emps.ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult AfterCreate(Emp emp)
        {
            db.Emps.Add(emp);
            db.SaveChanges();
            return Redirect("/Home/Index");
        }
        public IActionResult Edit(int? id)
        {
            Emp emp = db.Emps.Find(id);
            return View(emp);

        }
        public IActionResult AfterEdit(Emp empUpdated)
        {
            Emp empToBeUpdated = db.Emps.Find(empUpdated.Id);
            empToBeUpdated.Name = empUpdated.Name;
            empToBeUpdated.Address = empUpdated.Address;
            db.SaveChanges();
            return Redirect("/Home/Index");
        }
        public IActionResult Delete(int? id)
        {
            Emp emp = db.Emps.Find(id);
            db.Emps.Remove(emp);
            db.SaveChanges();
            return Redirect("/Home/Index");

        }


    }
}
