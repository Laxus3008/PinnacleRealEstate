using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClassLibrary.Models
{
    public class AdminUser
    {
        [Key]
        [Required, StringLength(25)]
        public string EmailId { get; set; }

        [Required, StringLength(15)]
        public string Password { get; set; }
    }
}
