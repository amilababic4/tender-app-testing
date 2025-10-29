using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AplikacijaZaTendere_tim3.Managers;

namespace AplikacijaZaTendere_tim3.Services
{
        public class IzvjestajService
        {
            private TenderManager tenderManager;

            public IzvjestajService(TenderManager tenderManager)
            {
                this.tenderManager = tenderManager;
            }

            public void GenerisiIzvjestaj()
            {
                var tenders = tenderManager.PretraziTenderPoNazivu(""); // Dohvati sve tendere

                if (tenders == null || !tenders.Any())
                {
                    Console.WriteLine("Nema dostupnih tendera za izvještaj.");
                    return;
                }

                int brojOtvorenih = tenders.Count(t => t.RokPrijave >= DateTime.Now);
                int brojZatvorenih = tenders.Count(t => t.RokPrijave < DateTime.Now);

                decimal prosjecnaVrijednost = tenders.Any() ? tenders.Average(t => t.ProcijenjenaVrijednost) : 0;

                Console.WriteLine("=== Izvještaj o tenderima ===");
                Console.WriteLine($"Ukupan broj tendera: {tenders.Count}");
                Console.WriteLine($"Broj otvorenih tendera: {brojOtvorenih}");
                Console.WriteLine($"Broj zatvorenih tendera: {brojZatvorenih}");
                Console.WriteLine($"Prosječna procijenjena vrijednost tendera: {prosjecnaVrijednost:C}");

                // Najveće vrijednosti po kategorijama
                var kategorije = tenders.GroupBy(t => t.Kategorija)
                                        .Select(g => new { Kategorija = g.Key, Prosjek = g.Average(t => t.ProcijenjenaVrijednost) });

                Console.WriteLine("Prosječna vrijednost tendera po kategorijama:");
                foreach (var k in kategorije)
                {
                    Console.WriteLine($"Kategorija: {k.Kategorija}, Prosjek: {k.Prosjek:C}");
                }

                Console.WriteLine("=============================");
            }
        }
    }