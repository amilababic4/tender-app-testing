using System;
using System.Collections.Generic;
using System.Linq;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;

namespace AplikacijaZaTendere_tim3
{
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
                    Console.WriteLine(" Vrijednost mora biti pozitivan broj. Pokušajte ponovo.");
            }

            DateTime datumObjave = DateTime.Now;
            Console.WriteLine($" Datum objave: {datumObjave:yyyy-MM-dd}");

            DateTime rokPrijave = UnesiRokPrijave(datumObjave);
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
            Console.WriteLine(" Tender uspješno kreiran!");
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
                        Console.WriteLine(" Rok prijave ne smije biti u prošlosti. Pokušajte ponovo.");
                    else
                        break;
                }
                else
                    Console.WriteLine(" Neispravan format datuma. Pokušajte ponovo.");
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
                        Console.WriteLine($" Datum završetka mora biti POSLIJE roka prijave ({rokPrijave:yyyy-MM-dd}). Pokušajte ponovo.");
                    else
                        break;
                }
                else
                    Console.WriteLine(" Neispravan format datuma. Pokušajte ponovo.");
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
                Console.WriteLine(" Neispravan ID.");
                return;
            }

            var tender = tenders.FirstOrDefault(t => t.Id == id);
            if (tender == null)
            {
                Console.WriteLine(" Tender sa datim ID-om ne postoji.");
                return;
            }

            tenders.Remove(tender);
            Console.WriteLine(" Tender uspješno obrisan!");
        }

        public void IzmijeniTender()
        {
            PrikaziSveTendere();
            Console.Write("Unesite ID tendera za izmjenu: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine(" Neispravan ID.");
                return;
            }

            var tender = tenders.FirstOrDefault(t => t.Id == id);
            if (tender == null)
            {
                Console.WriteLine(" Tender ne postoji.");
                return;
            }

            Console.Write("Novi naziv (Enter za zadržati trenutni): ");
            string noviNaziv = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(noviNaziv))
                tender.Naziv = noviNaziv;

            Console.Write("Novi opis (Enter za zadržati trenutni): ");
            string noviOpis = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(noviOpis))
                tender.Opis = noviOpis;

            Console.Write("Nova kategorija (Enter za zadržati trenutnu): ");
            string novaKategorija = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(novaKategorija))
                tender.Kategorija = novaKategorija;

            Console.Write("Nova procijenjena vrijednost (Enter za zadržati trenutnu): ");
            string novaVrijednost = Console.ReadLine();
            if (decimal.TryParse(novaVrijednost, out decimal vrijednost) && vrijednost > 0)
                tender.ProcijenjenaVrijednost = vrijednost;

            Console.WriteLine(" Tender uspješno izmijenjen!");
        }

        public Tender NadjiTenderPoId(int id) => tenders.FirstOrDefault(t => t.Id == id);
        public bool PostojiTender(int id) => tenders.Any(t => t.Id == id);
        public List<Tender> PretraziTenderPoNazivu(string naziv) =>
            tenders.Where(t => t.Naziv.Contains(naziv, StringComparison.OrdinalIgnoreCase)).ToList();
        public List<Tender> DohvatiSveTendere() => tenders;

        //  NAPREDNA PRETRAGA TENDERA 
        public List<Tender> NaprednaPretraga(
            string naziv = null,
            string kategorija = null,
            DateTime? datumObjaveOd = null,
            DateTime? datumObjaveDo = null,
            DateTime? rokPrijaveOd = null,
            DateTime? rokPrijaveDo = null,
            decimal? minVrijednost = null,
            decimal? maxVrijednost = null,
            string status = null,
            string sortirajPo = "prioritet")
        {
            IEnumerable<Tender> rezultat = tenders;

            // Filtriranje po kriterijima
            if (!string.IsNullOrWhiteSpace(naziv))
                rezultat = rezultat.Where(t => t.Naziv.Contains(naziv, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(kategorija))
                rezultat = rezultat.Where(t => t.Kategorija.Equals(kategorija, StringComparison.OrdinalIgnoreCase));

            if (datumObjaveOd.HasValue)
                rezultat = rezultat.Where(t => t.DatumObjave >= datumObjaveOd.Value);

            if (datumObjaveDo.HasValue)
                rezultat = rezultat.Where(t => t.DatumObjave <= datumObjaveDo.Value);

            if (rokPrijaveOd.HasValue)
                rezultat = rezultat.Where(t => t.RokPrijave >= rokPrijaveOd.Value);

            if (rokPrijaveDo.HasValue)
                rezultat = rezultat.Where(t => t.RokPrijave <= rokPrijaveDo.Value);

            if (minVrijednost.HasValue)
                rezultat = rezultat.Where(t => t.ProcijenjenaVrijednost >= minVrijednost.Value);

            if (maxVrijednost.HasValue)
                rezultat = rezultat.Where(t => t.ProcijenjenaVrijednost <= maxVrijednost.Value);

            if (!string.IsNullOrWhiteSpace(status))
            {
                DateTime sada = DateTime.Now;
                rezultat = rezultat.Where(t =>
                    status.Equals("aktivan", StringComparison.OrdinalIgnoreCase) ? t.RokPrijave > sada :
                    status.Equals("zavrsen", StringComparison.OrdinalIgnoreCase) ? t.DatumZavrsetka < sada :
                    status.Equals("u toku", StringComparison.OrdinalIgnoreCase) ? (t.DatumObjave <= sada && t.RokPrijave >= sada) :
                    true);
            }

            // Sortiranje po prioritetima
            rezultat = sortirajPo.ToLower() switch
            {
                "naziv" => rezultat.OrderBy(t => t.Naziv),
                "vrijednost" => rezultat.OrderByDescending(t => t.ProcijenjenaVrijednost),
                "datumobjave" => rezultat.OrderByDescending(t => t.DatumObjave),
                "rokprijave" => rezultat.OrderBy(t => t.RokPrijave),
                _ => rezultat.OrderBy(t => t.RokPrijave)
            };

            return rezultat.ToList();
        }

        public void PrikaziNaprednuPretragu(List<Tender> lista)
        {
            Console.WriteLine("=== Rezultati napredne pretrage ===");
            if (lista == null || !lista.Any())
            {
                Console.WriteLine("Nema rezultata koji odgovaraju zadanim kriterijima.");
                return;
            }

            foreach (var t in lista)
            {
                string status = DateTime.Now > t.DatumZavrsetka ? "Završen" :
                                DateTime.Now < t.RokPrijave ? "Otvoren" : "U toku";
                Console.WriteLine($"ID: {t.Id}, Naziv: {t.Naziv}, Kategorija: {t.Kategorija}, Vrijednost: {t.ProcijenjenaVrijednost:C}, Status: {status}");
                Console.WriteLine($"Objavljen: {t.DatumObjave:yyyy-MM-dd}, Rok prijave: {t.RokPrijave:yyyy-MM-dd}, Zavrsetak: {t.DatumZavrsetka:yyyy-MM-dd}");
                Console.WriteLine("-------------------------------");
            }
        }


        // EVALUACIJA TENDERA I PONUDA
        public void EvaluirajTendereIPonude(PonudaManager ponudaManager)
        {
            Console.WriteLine("=== Evaluacija tendera i ponuda ===");

            if (tenders == null || !tenders.Any())
            {
                Console.WriteLine("Nema dostupnih tendera za evaluaciju.");
                return;
            }

            foreach (var tender in tenders)
            {
                Console.WriteLine($"\nTender: {tender.Naziv} (ID: {tender.Id})");

                var ponude = ponudaManager.PregledPonudaZaTender(tender.Id);

                if (ponude == null || !ponude.Any())
                {
                    Console.WriteLine("Nema ponuda za ovaj tender.");
                    continue;
                }

                // Filtriranje aktivnih tendera
                if (DateTime.Now < tender.DatumObjave)
                {
                    Console.WriteLine("Tender još nije aktivan.");
                    continue;
                }
                else if (DateTime.Now > tender.DatumZavrsetka)
                {
                    Console.WriteLine("Tender je završen — počinje analiza ponuda...");
                }
                else if (DateTime.Now > tender.RokPrijave && DateTime.Now <= tender.DatumZavrsetka)
                {
                    Console.WriteLine("Rok za prijave je istekao, tender u fazi evaluacije.");
                }
                else
                {
                    Console.WriteLine("Tender je trenutno otvoren za prijave.");
                    continue;
                }

                // Odabir najbolje ponude
                var najnizaPonuda = ponude.OrderBy(p => p.Iznos).FirstOrDefault();

                if (najnizaPonuda != null)
                {
                    if (najnizaPonuda.Iznos < 0)
                        Console.WriteLine("Upozorenje: Ponuda ima negativan iznos!");
                    else if (najnizaPonuda.Iznos == 0)
                        Console.WriteLine("Ponuda sa nulom iznosa nije validna!");
                    else if (najnizaPonuda.Iznos > tender.ProcijenjenaVrijednost)
                        Console.WriteLine($"Ponuda {najnizaPonuda.Ponudjac} premašuje vrijednost tendera ({tender.ProcijenjenaVrijednost:C}).");
                    else if (najnizaPonuda.Iznos < tender.ProcijenjenaVrijednost / 10)
                        Console.WriteLine($"Ponuda {najnizaPonuda.Ponudjac} je sumnjivo niska!");
                    else
                        Console.WriteLine($"Najbolja ponuda: {najnizaPonuda.Ponudjac}, Iznos: {najnizaPonuda.Iznos:C}");
                }

                // Analiza svih ponuda
                foreach (var p in ponude)
                {
                    if (p.Iznos <= 0)
                        Console.WriteLine($"Ponuda {p.Ponudjac} ima nevažeći iznos.");
                    else if (p.DatumPredaje > tender.RokPrijave)
                        Console.WriteLine($"Ponuda {p.Ponudjac} je predana nakon roka!");
                    else if (p.Iznos > tender.ProcijenjenaVrijednost)
                        Console.WriteLine($"Ponuda {p.Ponudjac} premašuje budžet tendera.");
                    else if (p.Iznos == najnizaPonuda?.Iznos)
                        Console.WriteLine($"{p.Ponudjac} ima najbolju ponudu!");
                    else
                        Console.WriteLine($"Ponuda {p.Ponudjac} je validna ali nije najpovoljnija.");
                }

                Console.WriteLine("-------------------------------");
            }

            Console.WriteLine("\nEvaluacija završena.");
        }

        //dodano za tdd
        public void ZatvoriTender(int tenderId, PonudaManager ponudaManager)
        {
            var tender = NadjiTenderPoId(tenderId);
            if (tender == null)
                throw new Exception("Tender ne postoji");

            if (tender.Status == "Zatvoren")
                throw new Exception("Tender je već zatvoren");

            // Brisanje ponuda predanih nakon roka
            var svePonude = ponudaManager.PregledPonudaZaTender(tenderId);
            foreach (var p in svePonude.Where(x => x.DatumPredaje > tender.RokPrijave).ToList())
            {
                ponudaManager.ObrisiPonudu(p.Id);
            }

            tender.Status = "Zatvoren";
        }

        //za whitebox dodano
        public void DodajTender(Tender t)
        {
            tenders.Add(t);
        }





    }


}