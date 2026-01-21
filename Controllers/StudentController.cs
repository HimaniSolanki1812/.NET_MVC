using MVC.Data;
using MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC.Controllers
{
    public class StudentController : Controller
    {
        STUDENTDB db = new STUDENTDB();

        [HttpGet]
        public ActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddStudent(Student s1)
        {
            if (ModelState.IsValid)
            {
                db.addstudent(s1);
                Response.Write("Student added successfully!");
            }
            return View();
        }
        [HttpGet]
        public ActionResult EditStudent()
        {
            return View();

        }
        [HttpPost]
        public ActionResult EditStudent(Student s1)
        {
            if (ModelState.IsValid)
            {
                db.updatestudent(s1);
            }
            return View();  
        }
        [HttpGet]
        public ActionResult removeStudent()
        {
            return View();

        }
        [HttpPost]
        public ActionResult removeStudent(Student s1)
        {
            if (ModelState.IsValid)
            {
                db.removestudent(s1);
            }
            return View();
        }

    }
}
