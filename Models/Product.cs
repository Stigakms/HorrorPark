using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorrorPark.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Price { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public string StatusText
        {
            get
            {
                if (Status == "Active") return "Работает";
                if (Status == "Maintenance") return "Ремонт";
                return "Неизвестно";
            }
        }
    }
}
