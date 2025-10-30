using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Georgiu_Ligia_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        // navigation property

        public ICollection<Book>? Books { get; set; }
    }
}
