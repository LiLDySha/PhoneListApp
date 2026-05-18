using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneListApp
{
    public class Phone
    {
        public string Title { get; set; }
        public string Company { get; set; }
        public decimal Price { get; set; }

        public Phone() { }

        public Phone(string title, string company, decimal price)
        {
            Title = title;
            Company = company;
            Price = price;
        }
    }
}
