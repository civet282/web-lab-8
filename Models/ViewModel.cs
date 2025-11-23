using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace lab_7.Models
{
    public class ViewModel
    {
        public string SearchString {  get; set; }
        public int? CampusID {  get; set; }
        public List<UniversityCampus> Campuses { get; set; }
        public List<Student> Students { get; set; }

    }
}