using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Models
{
    public class Books
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public int ISBN { get; set; }
        public decimal Price { get; set; }
        public  int  NumberOfPages { get; set; }
        public int PublishYear { get; set; }
        public bool InStock { get; set; }


    }
}
