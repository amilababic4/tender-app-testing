using System;
using System.Collections.Generic;
using System.Linq;

namespace AplikacijaZaTender_tim3
{
    public class Tender
    {
        public int ID { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public DateTime DatumObjave { get; set; }
        public DateTime RokPrijave { get; set; }
        public DateTime DatumZavrsetka { get; set; }
        public string Kategorija { get; set; }
        public decimal ProcijenjenaVrijednost { get; set; }
    }

    public class Ponuda
    {
        public int ID { get; set; }
        public int TenderID { get; set; }
        public string Ponudjac { get; set; }
        public decimal Iznos { get; set; }
        public DateTime DatumPredaje { get; set; }
    }

    class Program
    {
        static List<Tender> tenders = new List<Tender>();
        static List<Ponuda> ponude = new List<Ponuda>();
        static int tenderIDCounter = 1;
        static int ponudaIDCounter = 1;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Odaberite aktera:");
                Console.WriteLine("1. Administrator");
                Console.WriteLine("2. Ponuđač");
                Console.WriteLine("3. Zaposlenik institucije");
                Console.WriteLine("0. Izlaz");
                Console.Write("Vaš odabir: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AdministratorMenu(); break;
                    case "2": PonudjacMenu(); break;
                    case "3": ZaposlenikMenu(); break;
                    case "0": return;
                    default: Console.WriteLine("Nevažeći odabir."); Console.ReadLine(); break;
                }
            }
        }

        static void AdministratorMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ADMINISTRATOR - Odaberite opciju:");
                Console.WriteLine("1. Upravljanje tenderima");
                Console.WriteLine("2. Pregled ponuda");
                Console.WriteLine("3. Generisanje izvještaja");
                Console.WriteLine("0. Povratak");
                Console.Write("Vaš odabir: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": TenderCRUD(); break;
                    case "2": PregledPonuda(); break;
                    case "3": GenerisanjeIzvjestaja(); break;
                    case "0": return;
                    default: Console.WriteLine("Nevažeći odabir."); Console.ReadLine(); break;
                }
            }
        }

        static void PonudjacMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("PONUĐAČ - Odaberite opciju:");
                Console.WriteLine("1. Predaja ponude");
                Console.WriteLine("2. Pretraga i filtriranje tendera");
                Console.WriteLine("0. Povratak");
                Console.Write("Vaš odabir: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": PredajaPonude(); break;
                    case "2": PretragaTendera(); break;
                    case "0": return;
                    default: Console.WriteLine("Nevažeći odabir."); Console.ReadLine(); break;
                }
            }
        }

        static void ZaposlenikMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ZAPOSLENIK - Odaberite opciju:");
                Console.WriteLine("1. Pretraga i filtriranje tendera");
                Console.WriteLine("2. Pomoc u izvještajima");
                Console.WriteLine("0. Povratak");
                Console.Write("Vaš odabir: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": PretragaTendera(); break;
                    case "2": GenerisanjeIzvjestaja(); break;
                    case "0": return;
                    default: Console.WriteLine("Nevažeći odabir."); Console.ReadLine(); break;
                }
            }
        }

        static void TenderCRUD()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("UPRAVLJANJE TENDERIMA:");
                Console.WriteLine("1. Kreiraj tender");
                Console.WriteLine("2. Pregled tendera");
                Console.WriteLine("3. Izmijeni tender");
                Console.WriteLine("4. Obriši tender");
                Console.WriteLine("0. Povratak");
                Console.Write("Vaš odabir: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": KreirajTender(); break;
                    case "2": PregledTender(); break;
                    case "3": IzmijeniTender(); break;
                    case "4": ObrisiTender(); break;
                    case "0": return;
                    default: Console.WriteLine("Nevažeći odabir."); Console.ReadLine(); break;
                }
            }
        }

        static void KreirajTender()
        {
            Console.Clear();
            Tender t = new Tender();
            t.ID = tenderIDCounter++;

            Console.Write("Naziv: ");
            t.Naziv = Console.ReadLine();

            Console.Write("Opis: ");
            t.Opis = Console.ReadLine();

            // Datum objave je automatski
            t.DatumObjave = DateTime.Now;
            Console.WriteLine($"Datum objave: {t.DatumObjave:yyyy-MM-dd}");

            // Rok prijave mora biti u budućnosti
            t.RokPrijave = UnesiRokPrijave();

            // Datum završetka mora biti poslije roka prijave
            t.DatumZavrsetka = UnesiDatumZavrsetka(t.RokPrijave);

            Console.Write("Kategorija: ");
            t.Kategorija = Console.ReadLine();

            decimal vrijednost;
            while (true)
            {
                Console.Write("Procijenjena vrijednost: ");
                if (decimal.TryParse(Console.ReadLine(), out vrijednost) && vrijednost > 0)
                    break;
                else
                    Console.WriteLine("Vrijednost mora biti pozitivan broj.");
            }
            t.ProcijenjenaVrijednost = vrijednost;

            if (tenders.Any(x => x.Naziv == t.Naziv))
            {
                Console.WriteLine("Tender sa tim nazivom već postoji!");
            }
            else
            {
                tenders.Add(t);
                Console.WriteLine("Tender kreiran.");
            }
            Console.ReadLine();
        }

        static DateTime UnesiRokPrijave()
        {
            DateTime rok;
            while (true)
            {
                Console.Write("Unesite rok prijave (yyyy-MM-dd): ");
                if (DateTime.TryParse(Console.ReadLine(), out rok))
                {
                    if (rok <= DateTime.Now)
                        Console.WriteLine("Rok prijave ne smije biti u prošlosti. Pokušajte ponovo.");
                    else break;
                }
                else Console.WriteLine("Neispravan format datuma.");
            }
            return rok;
        }

        static DateTime UnesiDatumZavrsetka(DateTime rokPrijave)
        {
            DateTime datum;
            while (true)
            {
                Console.Write("Unesite datum završetka tendera (yyyy-MM-dd): ");
                if (DateTime.TryParse(Console.ReadLine(), out datum))
                {
                    if (datum <= rokPrijave)
                        Console.WriteLine("Datum završetka mora biti nakon roka prijave. Pokušajte ponovo.");
                    else break;
                }
                else Console.WriteLine("Neispravan format datuma.");
            }
            return datum;
        }

        static void PregledTender()
        {
            Console.Clear();
            Console.WriteLine("Svi tendere:");
            foreach (var t in tenders)
            {
                Console.WriteLine($"{t.ID} - {t.Naziv}, {t.Kategorija}, {t.DatumObjave:yyyy-MM-dd} - {t.RokPrijave:yyyy-MM-dd}, {t.ProcijenjenaVrijednost} KM");
            }
            Console.ReadLine();
        }

        static void IzmijeniTender()
        {
            PregledTender();
            Console.Write("Unesite ID tendera za izmjenu: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;
            Tender t = tenders.FirstOrDefault(x => x.ID == id);
            if (t != null)
            {
                Console.Write("Novi naziv: ");
                t.Naziv = Console.ReadLine();
                Console.Write("Novi opis: ");
                t.Opis = Console.ReadLine();

                // Datum objave ostaje isti, samo se prikazuje
                Console.WriteLine($"Datum objave (ostaje isti): {t.DatumObjave:yyyy-MM-dd}");

                t.RokPrijave = UnesiRokPrijave();
                t.DatumZavrsetka = UnesiDatumZavrsetka(t.RokPrijave);

                Console.Write("Nova kategorija: ");
                t.Kategorija = Console.ReadLine();

                decimal vrijednost;
                while (true)
                {
                    Console.Write("Nova procijenjena vrijednost: ");
                    if (decimal.TryParse(Console.ReadLine(), out vrijednost) && vrijednost > 0)
                        break;
                    else Console.WriteLine("Vrijednost mora biti pozitivan broj.");
                }
                t.ProcijenjenaVrijednost = vrijednost;

                Console.WriteLine("Tender izmijenjen.");
            }
            else Console.WriteLine("Tender ne postoji.");
            Console.ReadLine();
        }

        static void ObrisiTender()
        {
            PregledTender();
            Console.Write("Unesite ID tendera za brisanje: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) return;
            Tender t = tenders.FirstOrDefault(x => x.ID == id);
            if (t != null)
            {
                tenders.Remove(t);
                Console.WriteLine("Tender obrisan.");
            }
            else Console.WriteLine("Tender ne postoji.");
            Console.ReadLine();
        }

        static void PredajaPonude()
        {
            PretragaTendera();
            Console.Write("Unesite ID tendera za predaju ponude: ");
            if (!int.TryParse(Console.ReadLine(), out int tenderID)) return;
            Tender t = tenders.FirstOrDefault(x => x.ID == tenderID);
            if (t == null) { Console.WriteLine("Tender ne postoji."); Console.ReadLine(); return; }

            Ponuda p = new Ponuda();
            p.ID = ponudaIDCounter++;
            p.TenderID = tenderID;

            Console.Write("Ime ponuđača: ");
            p.Ponudjac = Console.ReadLine();

            decimal iznos;
            while (true)
            {
                Console.Write("Iznos ponude: ");
                if (decimal.TryParse(Console.ReadLine(), out iznos) && iznos > 0) break;
                else Console.WriteLine("Iznos mora biti pozitivan!");
            }
            p.Iznos = iznos;

            DateTime datumPredaje;
            while (true)
            {
                Console.Write("Datum predaje (yyyy-MM-dd): ");
                if (DateTime.TryParse(Console.ReadLine(), out datumPredaje))
                {
                    if (datumPredaje > t.RokPrijave)
                        Console.WriteLine("Datum predaje je nakon roka! Pokušajte ponovo.");
                    else break;
                }
                else Console.WriteLine("Neispravan format datuma.");
            }
            p.DatumPredaje = datumPredaje;

            ponude.Add(p);
            Console.WriteLine("Ponuda predana.");
            Console.ReadLine();
        }

        static void PregledPonuda()
        {
            Console.Clear();
            Console.WriteLine("Sve ponude:");
            foreach (var p in ponude)
            {
                Tender t = tenders.FirstOrDefault(x => x.ID == p.TenderID);
                Console.WriteLine($"{p.ID} - {p.Ponudjac} za tender {t?.Naziv}, Iznos: {p.Iznos}, Datum: {p.DatumPredaje:yyyy-MM-dd}");
            }
            Console.ReadLine();
        }

        static void PretragaTendera()
        {
            Console.Clear();
            Console.Write("Unesite naziv tendera ili dio naziva: ");
            string search = Console.ReadLine().ToLower();
            var results = tenders.Where(t => t.Naziv.ToLower().Contains(search)).ToList();

            Console.WriteLine("Rezultati pretrage:");
            foreach (var t in results)
            {
                Console.WriteLine($"{t.ID} - {t.Naziv}, {t.Kategorija}, {t.DatumObjave:yyyy-MM-dd} - {t.RokPrijave:yyyy-MM-dd}, {t.ProcijenjenaVrijednost} KM");
            }
            Console.ReadLine();
        }

        static void GenerisanjeIzvjestaja()
        {
            Console.Clear();
            Console.WriteLine("IZVJEŠTAJ:");
            Console.WriteLine($"Ukupno tendera: {tenders.Count}");
            Console.WriteLine($"Ukupno ponuda: {ponude.Count}");
            if (ponude.Count > 0)
            {
                Console.WriteLine($"Prosječna vrijednost ponuda: {ponude.Average(p => p.Iznos):F2} KM");
            }
            Console.ReadLine();
        }
    }
}
