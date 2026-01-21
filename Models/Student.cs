using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC.Models
{
    public class Student
    {
            [Key]
            [Required(ErrorMessage = "ID is required")]
            public int studentID { get; set; }
            [Required(ErrorMessage = "Name is required")]
            public string studentName { get; set; }
            public string studentCity { get; set; }
        }
    }

