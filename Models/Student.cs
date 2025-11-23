using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace lab_7.Models
{
    public class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Campus { get; set; }
        public int CampusID { get; set; }
        //Navigation property
        [ForeignKey("CampusID")]
        public virtual UniversityCampus UniversityCampus { get; set; }

    }
}