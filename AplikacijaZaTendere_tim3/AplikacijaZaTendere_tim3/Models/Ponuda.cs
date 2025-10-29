using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplikacijaZaTendere_tim3.Models
{
    public class Ponuda
    {
        public int Id { get; set; }
        public int TenderId { get; set; }
        public string Ponudjac { get; set; }
        public decimal Iznos { get; set; }
        public DateTime DatumPredaje { get; set; }
    }
}