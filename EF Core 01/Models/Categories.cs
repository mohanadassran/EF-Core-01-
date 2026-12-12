using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    public class Categories
    {
        public int Id { get; set; }
        public string Name { get; set; }=null!;
        public string Description { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
