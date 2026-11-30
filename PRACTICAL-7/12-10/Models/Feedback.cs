using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _12_10.Models
{
    public class Feedback
    {

        public string EnrollmentNo { get; set; }

        public string StudentName { get; set; }

        public string Subject { get; set; }

        public int Rating { get; set; }

        public string Comments { get; set; }
    }
}