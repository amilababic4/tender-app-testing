using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanManagement.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public int Broj { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public Customer(int id, int broj, string name, string email)
        {
            Id = id;
            Broj = broj;
            Name = name;
            Email = email;
        }
    }

}
