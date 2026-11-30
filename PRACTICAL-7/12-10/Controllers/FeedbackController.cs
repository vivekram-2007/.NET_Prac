using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using _12_10.Models;

namespace _12_10.Controllers
{
    public class FeedbackController : Controller
    {
        static List<Feedback> feedbackList = new List<Feedback>();
        public ActionResult Create()
        { return View(); }
        public ActionResult Index()
        { return View(); }

        
        [HttpPost]

        public ActionResult Create(Feedback feedback)
        {
            feedbackList.Add(feedback);
            return RedirectToAction("List");

        }
        public ActionResult List()
        {
            return View(feedbackList);
        }
    }
}