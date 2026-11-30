using System.Web.Mvc;
using SmartCampusPortal.DAL;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers
{
    // MVC controller: handles the web pages
    public class ServiceRequestController : Controller
    {
        private readonly ServiceRequestDAL _dal = new ServiceRequestDAL();

        // GET: /ServiceRequest  (list with search + status filter)
        public ActionResult Index(string search, string status)
        {
            ViewBag.Search = search;
            ViewBag.Status = status;
            return View(_dal.GetAll(search, status));
        }

        // GET: /ServiceRequest/Details/1
        public ActionResult Details(int id)
        {
            ServiceRequest request = _dal.GetById(id);
            if (request == null)
            {
                return HttpNotFound();
            }
            return View(request);
        }

        // GET: /ServiceRequest/Create
        public ActionResult Create()
        {
            return View(new ServiceRequest { Priority = "Medium", Status = "Pending" });
        }

        // POST: /ServiceRequest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ServiceRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }
            _dal.Insert(request);
            TempData["Message"] = "Service request submitted successfully.";
            return RedirectToAction("Index");
        }

        // GET: /ServiceRequest/Edit/1
        public ActionResult Edit(int id)
        {
            ServiceRequest request = _dal.GetById(id);
            if (request == null)
            {
                return HttpNotFound();
            }
            return View(request);
        }

        // POST: /ServiceRequest/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ServiceRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }
            if (!_dal.Update(request))
            {
                return HttpNotFound();
            }
            TempData["Message"] = "Service request updated successfully.";
            return RedirectToAction("Index");
        }

        // POST: /ServiceRequest/Delete/1  (button in the list, with a confirm box)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (_dal.Delete(id))
            {
                TempData["Message"] = "Service request deleted.";
            }
            return RedirectToAction("Index");
        }

        // GET: /ServiceRequest/Dashboard
        public ActionResult Dashboard()
        {
            return View(_dal.GetSummary());
        }
    }
}
