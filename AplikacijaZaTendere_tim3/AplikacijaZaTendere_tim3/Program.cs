using System;
using System.Collections.Generic;
using System.Linq;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Services;


namespace AplikacijaZaTendere_tim3
{
    class Program
    {
        static void Main(string[] args)
        {

            AplikacijaZaTendere_tim3.WhiteBoxTest_NaprednaPretraga.PokreniSveTestove();
            return;
            // Inicijalizacija managera i servisa
            TenderManager tenderManager = new TenderManager();
            PonudaManager ponudaManager = new PonudaManager();
            IzvjestajService izvjestajService = new IzvjestajService(tenderManager);

            bool kraj = false;
            while (!kraj)
            {
                Console.Clear();
                Console.WriteLine("===== GLAVNI MENI =====");
                Console.WriteLine("1. Administrator");
                Console.WriteLine("2. Ponuđač");
                Console.WriteLine("3. Zaposlenik institucije");
                Console.WriteLine("0. Izlaz");
                Console.Write("Odabir: ");
                string izbor = Console.ReadLine();

                switch (izbor)
                {
                    case "1":
                        AdministratorMenu(tenderManager, ponudaManager, izvjestajService);
                        break;
                    case "2":
                        PonudjacMenu(tenderManager, ponudaManager);
                        break;
                    case "3":
                        ZaposlenikMenu(tenderManager, izvjestajService, ponudaManager);
                        break;
                    case "0":
                        kraj = true;
                        break;
                    default:
                        Console.WriteLine(" Nevažeći unos!");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // ADMINISTRATOR MENU 
        static void AdministratorMenu(TenderManager tenderManager, PonudaManager ponudaManager, IzvjestajService izvjestajService)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ADMINISTRATOR ===");
                Console.WriteLine("1. Upravljanje tenderima");
                Console.WriteLine("2. Pregled ponuda (sortirano)");
                Console.WriteLine("3. Generisanje izvještaja");
                Console.WriteLine("4. Evaluacija tendera i ponuda");
                Console.WriteLine("0. Nazad");
                Console.Write("Odabir: ");
                string izbor = Console.ReadLine();

                switch (izbor)
                {
                    case "1":
                        UpravljanjeTenderima(tenderManager);
                        break;
                    case "2":
                        SortirajPonude(ponudaManager);
                        break;
                    case "3":
                        tenderManager.PrikaziSveTendere();
                        Console.Write("\nUnesite ID tendera za izvještaj: ");

                        if (int.TryParse(Console.ReadLine(), out int idTendera))
                        {
                            var tender = tenderManager.NadjiTenderPoId(idTendera);

                            if (tender != null)
                            {
                                string izvjestaj = izvjestajService.GenerisiDetaljanIzvjestaj(tender);
                                Console.Clear();
                                Console.WriteLine(izvjestaj);
                            }
                            else
                            {
                                Console.WriteLine(" Tender s tim ID-jem ne postoji!");
                            }
                        }
                        else
                        {
                            Console.WriteLine(" Neispravan unos ID-a!");
                        }

                        Console.ReadLine();
                        break;
                    case "4":
                        tenderManager.EvaluirajTendereIPonude(ponudaManager);
                        Console.ReadLine();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine(" Nevažeći unos!");
                        Console.ReadLine();
                        break;
                }
            }
        }

        //  PONUĐAČ MENU 
        static void PonudjacMenu(TenderManager tenderManager, PonudaManager ponudaManager)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== PONUĐAČ ===");
                Console.WriteLine("1. Predaj ponudu");
                Console.WriteLine("2. Pregled tendera (sortirano)");
                Console.WriteLine("3. Pregled tendera (nesortirano)");
                Console.WriteLine("4.Izmijeni ponudu");
                Console.WriteLine("0. Nazad");
                Console.Write("Odabir: ");
                string izbor = Console.ReadLine();

                switch (izbor)
                {
                    case "1":
                        PredajaPonude(tenderManager, ponudaManager);
                        break;
                    case "2":
                        SortirajTendere(tenderManager);
                        break;
                    case "3":
                        tenderManager.PrikaziSveTendere();
                        Console.ReadLine();
                        break;

                    case "4":
                        Console.Write("Unesite svoje ime (ponuđač): ");
                        string imePonudjaca = Console.ReadLine();

                        var ponude = ponudaManager.PregledPonudaZaPonudjaca(imePonudjaca);
                        if (ponude.Count == 0)
                        {
                            Console.WriteLine("Nemate nijednu ponudu.");
                            Console.ReadLine();
                            break;
                        }

                        Console.WriteLine("Vaše ponude:");
                        foreach (var p in ponude)
                            Console.WriteLine($"ID: {p.Id}, TenderID: {p.TenderId}, Iznos: {p.Iznos}, Datum: {p.DatumPredaje}");

                        Console.Write("Unesite ID ponude koju želite izmijeniti: ");
                        if (int.TryParse(Console.ReadLine(), out int idIzmjena))
                        {
                            // Provjera da li postoji ponuda s tim ID-jem
                            var ponudaZaIzmjenu = ponude.FirstOrDefault(p => p.Id == idIzmjena);
                            if (ponudaZaIzmjenu == null)
                            {
                                Console.WriteLine(" Ponuda s tim ID-jem ne postoji!");
                                Console.ReadLine();
                                break; //  odmah prekid
                            }

                            Console.Write("Novi iznos: ");
                            if (decimal.TryParse(Console.ReadLine(), out decimal noviIznos))
                            {
                                try
                                {
                                    var nova = new Ponuda { Id = idIzmjena, Iznos = noviIznos };
                                    ponudaManager.IzmijeniPonudu(nova, imePonudjaca);
                                    Console.WriteLine(" Ponuda uspješno izmijenjena!");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($" Greška: {ex.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine(" Pogrešan unos iznosa!");
                            }
                        }
                        else
                        {
                            Console.WriteLine(" Pogrešan unos ID-a!");
                        }

                        Console.ReadLine();
                        break;


                    case "0":
                        return;
                    default:
                        Console.WriteLine(" Nevažeći unos!");
                        Console.ReadLine();
                        break;
                }
            }
        }

        //  ZAPOSLENIK MENU 
        static void ZaposlenikMenu(TenderManager tenderManager, IzvjestajService izvjestajService, PonudaManager ponudaManager)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ZAPOSLENIK ===");
                Console.WriteLine("1. Pretraga tendera po nazivu");
                Console.WriteLine("2. Generisanje izvještaja");
                Console.WriteLine("3. Pregled ponuda");
                Console.WriteLine("4. Napredna pretraga tendera");
                Console.WriteLine("0. Nazad");
                Console.Write("Odabir: ");
                string izbor = Console.ReadLine();

                switch (izbor)
                {
                    case "1":
                        Console.Write("Unesite pojam za pretragu: ");
                        string naziv = Console.ReadLine();
                        var rezultati = tenderManager.PretraziTenderPoNazivu(naziv);
                        foreach (var t in rezultati)
                            Console.WriteLine($"{t.Id} - {t.Naziv}, {t.Kategorija}, Vrijednost: {t.ProcijenjenaVrijednost:C}");
                        Console.ReadLine();
                        break;
                    case "2":
                        tenderManager.PrikaziSveTendere();
                        Console.Write("\nUnesite ID tendera za izvještaj: ");

                        if (int.TryParse(Console.ReadLine(), out int idTendera))
                        {
                            var tender = tenderManager.NadjiTenderPoId(idTendera);

                            if (tender != null)
                            {
                                string izvjestaj = izvjestajService.GenerisiDetaljanIzvjestaj(tender);
                                Console.Clear();
                                Console.WriteLine(izvjestaj);
                            }
                            else
                            {
                                Console.WriteLine(" Tender s tim ID-jem ne postoji!");
                            }
                        }
                        else
                        {
                            Console.WriteLine(" Neispravan unos ID-a!");
                        }

                        Console.ReadLine();
                        break;
                    case "3":
                        SortirajPonude(ponudaManager);
                        break;
                    case "4":
                        NaprednaPretragaTenderi(tenderManager);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine(" Nevažeći unos!");
                        Console.ReadLine();
                        break;
                }
            }
        }

        //  NAPREDNA PRETRAGA TENDERA 
        static void NaprednaPretragaTenderi(TenderManager tenderManager)
        {
            Console.Clear();
            Console.WriteLine("=== Napredna pretraga tendera ===");

            Console.Write("Naziv (Enter za preskočiti): ");
            string naziv = Console.ReadLine();

            Console.Write("Kategorija (Enter za preskočiti): ");
            string kategorija = Console.ReadLine();

            Console.Write("Minimalna vrijednost (Enter za preskočiti): ");
            string minV = Console.ReadLine();
            decimal? minVrijednost = decimal.TryParse(minV, out var mv) ? mv : null;

            Console.Write("Maksimalna vrijednost (Enter za preskočiti): ");
            string maxV = Console.ReadLine();
            decimal? maxVrijednost = decimal.TryParse(maxV, out var mxv) ? mxv : null;

            Console.Write("Status (aktivan / zavrsen / u toku / Enter za sve): ");
            string status = Console.ReadLine();

            var rezultat = tenderManager.NaprednaPretraga(
                naziv: naziv,
                kategorija: kategorija,
                minVrijednost: minVrijednost,
                maxVrijednost: maxVrijednost,
                status: status);

            tenderManager.PrikaziNaprednuPretragu(rezultat);
            Console.ReadLine();
        }

        //  UPRAVLJANJE TENDERIMA 
        static void UpravljanjeTenderima(TenderManager tenderManager)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== UPRAVLJANJE TENDERIMA ===");
                Console.WriteLine("1. Kreiraj tender");
                Console.WriteLine("2. Prikaz tendera (sortirano)");
                Console.WriteLine("3. Prikaz svih tendera (nesortirano)");
                Console.WriteLine("4. Izmijeni tender");
                Console.WriteLine("5. Obriši tender");
                Console.WriteLine("0. Nazad");
                Console.Write("Odabir: ");
                string izbor = Console.ReadLine();

                switch (izbor)
                {
                    case "1":
                        tenderManager.KreirajTender();
                        Console.ReadLine();
                        break;
                    case "2":
                        SortirajTendere(tenderManager);
                        break;
                    case "3":
                        tenderManager.PrikaziSveTendere();
                        Console.ReadLine();
                        break;
                    case "4":
                        tenderManager.IzmijeniTender();
                        Console.ReadLine();
                        break;
                    case "5":
                        tenderManager.ObrisiTender();
                        Console.ReadLine();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine(" Nevažeći unos!");
                        Console.ReadLine();
                        break;
                }
            }
        }

        //  PREDAVA PONUDE 
        static void PredajaPonude(TenderManager tenderManager, PonudaManager ponudaManager)
        {
            tenderManager.PrikaziSveTendere();
            Console.Write("Unesite ID tendera: ");
            if (!int.TryParse(Console.ReadLine(), out int tenderId)) return;

            var tender = tenderManager.NadjiTenderPoId(tenderId);
            if (tender == null)
            {
                Console.WriteLine("Tender ne postoji!");
                Console.ReadLine();
                return;
            }
            if (tender.RokPrijave < DateTime.Now)
            {
                Console.WriteLine("Rok prijave za ovaj tender je prošao!");
                Console.ReadLine();
                return;
            }

            Ponuda novaPonuda = new Ponuda
            {
                TenderId = tenderId,
                Ponudjac = "",
                Iznos = 0,
                DatumPredaje = DateTime.Now
            };

            Console.Write("Ime ponuđača: ");
            novaPonuda.Ponudjac = Console.ReadLine();

            Console.Write("Iznos ponude: ");
            decimal iznos;
            if (decimal.TryParse(Console.ReadLine(), out iznos))
                novaPonuda.Iznos = iznos;

            try
            {
                ponudaManager.DodajPonudu(novaPonuda, tenderManager);
                Console.WriteLine(" Ponuda dodana!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Greška: {ex.Message}");
            }
            Console.ReadLine();
        }

        //  SORTIRANJE TENDERA 
        static void SortirajTendere(TenderManager tenderManager)
        {
            Console.WriteLine("\n--- Sortiranje tendera ---");
            Console.WriteLine("1. Po nazivu");
            Console.WriteLine("2. Po datumu objave");
            Console.WriteLine("3. Po datumu završetka");
            Console.Write("Odaberi kriterij: ");
            string kriterij = Console.ReadLine();

            var tenderi = tenderManager.DohvatiSveTendere();

            IEnumerable<Tender> sortirani = kriterij switch
            {
                "1" => tenderi.OrderBy(t => t.Naziv),
                "2" => tenderi.OrderBy(t => t.DatumObjave),
                "3" => tenderi.OrderBy(t => t.DatumZavrsetka),
                _ => tenderi
            };

            Console.WriteLine("\n--- Sortirani tenderi ---");
            foreach (var t in sortirani)
                Console.WriteLine($"{t.Id} - {t.Naziv}, {t.Kategorija}, Objavljeno: {t.DatumObjave:yyyy-MM-dd}, Zavrsetak: {t.DatumZavrsetka:yyyy-MM-dd}");
            Console.ReadLine();
        }

        //  SORTIRANJE PONUDA 
        static void SortirajPonude(PonudaManager ponudaManager)
        {
            Console.WriteLine("\n--- Sortiranje ponuda ---");
            Console.WriteLine("1. Po imenu ponuđača");
            Console.WriteLine("2. Po iznosu");
            Console.WriteLine("3. Po datumu predaje");
            Console.Write("Odaberi kriterij: ");
            string kriterij = Console.ReadLine();

            var svePonude = ponudaManager.DohvatiSvePonude();

            IEnumerable<Ponuda> sortirane = kriterij switch
            {
                "1" => svePonude.OrderBy(p => p.Ponudjac),
                "2" => svePonude.OrderBy(p => p.Iznos),
                "3" => svePonude.OrderBy(p => p.DatumPredaje),
                _ => svePonude
            };

            Console.WriteLine("\n--- Sortirane ponude ---");
            foreach (var p in sortirane)
                Console.WriteLine($"ID: {p.Id} - {p.Ponudjac}, Iznos: {p.Iznos}, Datum: {p.DatumPredaje:yyyy-MM-dd}");
            Console.ReadLine();
        }
    }
}
