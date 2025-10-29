using System;
using System.Collections.Generic;
using System.Linq;
using AplikacijaZaTendere_tim3.Models;

namespace AplikacijaZaTendere_tim3
{
    public class Tender
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public DateTime DatumObjave { get; set; }
        public DateTime RokPrijave { get; set; }
        public DateTime DatumZavrsetka { get; set; }
        public string Kategorija { get; set; }
        public decimal ProcijenjenaVrijednost { get; set; }
    }

    public class TenderManager
    {
        private List<Tender> tenders = new List<Tender>();
        private int idCounter = 1;

        private int GenerisiIdTendera()
        {
            return idCounter++;
        }

        public void KreirajTender()
        {
            Console.WriteLine("=== Kreiranje novog tendera ===");

            Console.Write("Unesite naziv tendera: ");
            string naziv = Console.ReadLine();

            Console.Write("Unesite opis tendera: ");
            string opis = Console.ReadLine();

            Console.Write("Unesite kategoriju tendera: ");
            string kategorija = Console.ReadLine();

            decimal vrijednost;
            while (true)
            {
                Console.Write("Unesite procijenjenu vrijednost: ");
                if (decimal.TryParse(Console.ReadLine(), out vrijednost) && vrijednost > 0)
                    break;
                else
                    Console.WriteLine("❌ Vrijednost mora biti pozitivan broj. Pokušajte ponovo.");
            }

            // ✅ Datum objave se automatski postavlja
            DateTime datumObjave = DateTime.Now;
            Console.WriteLine($"📅 Datum objave: {datumObjave:yyyy-MM-dd}");

            // ✅ Rok prijave ne smije biti u prošlosti
            DateTime rokPrijave = UnesiRokPrijave(datumObjave);

            // ✅ Datum završetka mora biti poslije roka prijave
            DateTime datumZavrsetka = UnesiDatumZavrsetka(rokPrijave);

            Tender noviTender = new Tender
            {
                Id = GenerisiIdTendera(),
                Naziv = naziv,
                Opis = opis,
                Kategorija = kategorija,
                ProcijenjenaVrijednost = vrijednost,
                DatumObjave = datumObjave,
                RokPrijave = rokPrijave,
                DatumZavrsetka = datumZavrsetka
            };

            tenders.Add(noviTender);
            Console.WriteLine("✅ Tender uspješno kreiran!");
        }

        private DateTime UnesiRokPrijave(DateTime datumObjave)
        {
            DateTime rok;
            while (true)
            {
                Console.Write("Unesite rok prijave (yyyy-MM-dd): ");
                if (DateTime.TryParse(Console.ReadLine(), out rok))
                {
                    if (rok < datumObjave)
                        Console.WriteLine("❌ Rok prijave ne smije biti u prošlosti. Pokušajte ponovo.");
                    else
                        break;
                }
                else
                {
                    Console.WriteLine("❌ Neispravan format datuma. Pokušajte ponovo.");
                }
            }
            return rok;
        }

        private DateTime UnesiDatumZavrsetka(DateTime rokPrijave)
        {
            DateTime zavrsetak;
            while (true)
            {
                Console.Write("Unesite datum završetka tendera (yyyy-MM-dd): ");
                if (DateTime.TryParse(Console.ReadLine(), out zavrsetak))
                {
                    if (zavrsetak <= rokPrijave)
                        Console.WriteLine($"❌ Datum završetka mora biti POSLIJE roka prijave ({rokPrijave:yyyy-MM-dd}). Pokušajte ponovo.");
                    else
                        break;
                }
                else
                {
                    Console.WriteLine("❌ Neispravan format datuma. Pokušajte ponovo.");
                }
            }
            return zavrsetak;
        }

        public void PrikaziSveTendere()
        {
            Console.WriteLine("=== Lista svih tendera ===");
            if (!tenders.Any())
            {
                Console.WriteLine("Nema kreiranih tendera.");
                return;
            }

            foreach (var t in tenders)
            {
                Console.WriteLine($"ID: {t.Id}, Naziv: {t.Naziv}, Kategorija: {t.Kategorija}, Vrijednost: {t.ProcijenjenaVrijednost:C}");
                Console.WriteLine($"Datum objave: {t.DatumObjave:yyyy-MM-dd}, Rok prijave: {t.RokPrijave:yyyy-MM-dd}, Datum završetka: {t.DatumZavrsetka:yyyy-MM-dd}");
                Console.WriteLine($"Opis: {t.Opis}");
                Console.WriteLine("-------------------------------");
            }
        }

        public void ObrisiTender()
        {
            Console.Write("Unesite ID tendera za brisanje: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Neispravan ID.");
                return;
            }

            var tender = tenders.FirstOrDefault(t => t.Id == id);
            if (tender == null)
            {
                Console.WriteLine("❌ Tender sa datim ID-om ne postoji.");
                return;
            }

            tenders.Remove(tender);
            Console.WriteLine("✅ Tender uspješno obrisan!");
        }

        public Tender NadjiTenderPoId(int id)
        {
            return tenders.FirstOrDefault(t => t.Id == id);
        }

        public bool PostojiTender(int id)
        {
            return tenders.Any(t => t.Id == id);
        }

        public List<Tender> PretraziTenderPoNazivu(string naziv)
        {
            return tenders
                .Where(t => t.Naziv.Contains(naziv, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
