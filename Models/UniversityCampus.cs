using lab_7.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace lab_7.Models
{
    public class UniversityCampus
    {
        public int ID { get; set; }
        public string Name { get; set; }

        //Navigation property 
        public virtual ICollection<Student> Students { get; set; }

        public UniversityCampus()
        {
            Students = new HashSet<Student>();
        }
    }
}
