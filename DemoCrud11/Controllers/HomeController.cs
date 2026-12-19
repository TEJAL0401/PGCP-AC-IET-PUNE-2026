using DemoCrud11.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DemoCrud11.Controllers
{
    public class HomeController : Controller
    {
        public readonly PatientDbContext _context;
        public HomeController(PatientDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var result = _context.Patients.ToList();

            return result();
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Patient p)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Add(p);
                _context.SaveChanges();
            }
            return View(p);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var patient = _context.Patients.Find(id);
            return View(patient);

        }
        [HttpPost]
        public IActionResult Edit(Patient p)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Update(p);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(p);
        }
        public IActionResult Details(int id)
        {
            var patient = _context.Patients.Find(id);
            return View(patient);
        }
        public IActionResult Delete(int id)
        {
            var patient=_context.Patients.Find(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
