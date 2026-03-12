using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Concreate
{
    public class Category
    {
        [Key]
        //erişim beliyleyici türü değişken türü get set
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryDescryption { get; set; }
        public bool CategoryStatus { get; set; }
        public List<Blog> Blogs { get; set; }

    }
}
