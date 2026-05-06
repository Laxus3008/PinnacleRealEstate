using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClassLibrary.Models
{
    public class UserDetail
    {

        [Key]
        public int Id { get; set; }

        [Required, StringLength(35)]
        public string FirstName { get; set; }

        [Required, StringLength(35)]
        public string LastName { get; set; }

        [Required, StringLength(50)]
        public string EmailId { get; set; }

        [Required, StringLength(15)]
        public string Max_Budget { get; set; }

        [Required, StringLength(10)]
        public string Phone { get; set; }

        [Required, StringLength(35)]
        public string Location { get; set; }

        [Required, StringLength(35)]
        public string Property_Type { get; set; }
    }
}
