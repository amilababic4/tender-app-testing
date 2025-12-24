using System;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Managers;

namespace AplikacijaZaTendere_tim3
{
    public static class WhiteBoxTest_NaprednaPretraga
    {
        public static void PokreniSveTestove()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine(" WHITE-BOX TESTIRANJE: NaprednaPretraga ");
            Console.WriteLine("========================================\n");

            // 1️⃣ Inicijalizacija TenderManager-a
            TenderManager tenderManager = new TenderManager();

            // 2️⃣ RUČNO DODAVANJE TESTNIH PODATAKA
            // (white-box: kontrolisani ulaz)

            DodajTestniTender(tenderManager,
                "IT Tender",
                "Test tender IT",
                "IT",
                5000,
                DateTime.Now.AddDays(-10),
                DateTime.Now.AddDays(10),
                DateTime.Now.AddDays(20));

            DodajTestniTender(tenderManager,
                "Građevinski Tender",
                "Test tender gradjevina",
                "Gradjevina",
                20000,
                DateTime.Now.AddMonths(-2),
                DateTime.Now.AddMonths(-1),
                DateTime.Now.AddDays(-5));

            DodajTestniTender(tenderManager,
                "IT Tender 2",
                "Drugi IT tender",
                "IT",
                8000,
                DateTime.Now.AddDays(-5),
                DateTime.Now.AddDays(5),
                DateTime.Now.AddDays(15));

            // ===================== TESTNI SLUČAJEVI =====================

            // TEST 1 – Statement coverage (svi parametri aktivni)
            var rezultat1 = tenderManager.NaprednaPretraga(
                naziv: "IT",
                kategorija: "IT",
                minVrijednost: 1000,
                maxVrijednost: 10000,
                status: "aktivan",
                sortirajPo: "vrijednost"
            );
            Console.WriteLine($"TEST 1 – Svi parametri → Broj rezultata: {rezultat1.Count}");

            // TEST 2 – Branch coverage (svi IF = FALSE)
            var rezultat2 = tenderManager.NaprednaPretraga();
            Console.WriteLine($"TEST 2 – Bez parametara → Broj rezultata: {rezultat2.Count}");

            // TEST 3 – Status = zavrsen
            var rezultat3 = tenderManager.NaprednaPretraga(status: "zavrsen");
            Console.WriteLine($"TEST 3 – Status 'zavrsen' → Broj rezultata: {rezultat3.Count}");

            // TEST 4 – Status = u toku (AND uslov)
            var rezultat4 = tenderManager.NaprednaPretraga(status: "u toku");
            Console.WriteLine($"TEST 4 – Status 'u toku' → Broj rezultata: {rezultat4.Count}");

            // TEST 5 – Switch DEFAULT grana
            var rezultat5 = tenderManager.NaprednaPretraga(sortirajPo: "nepoznato");
            Console.WriteLine($"TEST 5 – Default sortiranje → Broj rezultata: {rezultat5.Count}");

            Console.WriteLine("\n========================================");
            Console.WriteLine(" KRAJ WHITE-BOX TESTIRANJA ");
            Console.WriteLine("========================================");

            Console.ReadLine();
        }

        // ===================== POMOĆNA METODA =====================
        // Dozvoljena za white-box: kontrolisano punjenje liste

        private static void DodajTestniTender(
            TenderManager manager,
            string naziv,
            string opis,
            string kategorija,
            decimal vrijednost,
            DateTime datumObjave,
            DateTime rokPrijave,
            DateTime datumZavrsetka)
        {
            var tender = new Tender
            {
                Id = manager.DohvatiSveTendere().Count + 1,
                Naziv = naziv,
                Opis = opis,
                Kategorija = kategorija,
                ProcijenjenaVrijednost = vrijednost,
                DatumObjave = datumObjave,
                RokPrijave = rokPrijave,
                DatumZavrsetka = datumZavrsetka
            };

            manager.DohvatiSveTendere().Add(tender);
        }
    }
}