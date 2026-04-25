using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment02.Classes
{
    internal class Badge
    {
        public int BadgeID { get; set; }

        [Required]
        public string DateIssued { get; set; }

        public string Registration { get; set; }
    }
}
