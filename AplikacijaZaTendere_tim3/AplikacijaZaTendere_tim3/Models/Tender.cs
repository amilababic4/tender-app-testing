using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplikacijaZaTendere_tim3.Models
{
    public class Tender
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public DateTime DatumObjave { get; set; }
        public DateTime RokPrijave { get; set; }
        public string Kategorija { get; set; }
        public decimal ProcijenjenaVrijednost { get; set; }
    }
}