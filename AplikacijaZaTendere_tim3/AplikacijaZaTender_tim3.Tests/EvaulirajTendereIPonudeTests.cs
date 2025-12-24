using NUnit.Framework;
using System;
using AplikacijaZaTendere_tim3;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Managers;

namespace AplikacijaZaTendere_tim3.Tests
{
    [TestFixture]
    public class EvaluacijaTenderaTests
    {
        private TenderManager tenderManager;
        private PonudaManager ponudaManager;

        [SetUp]
        public void SetUp()
        {
            tenderManager = new TenderManager();
            ponudaManager = new PonudaManager();
        }

        // 🔹 Nema tendera
        [Test]
        public void EvaluirajTendere_NemaTendera()
        {
            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Nema dostupnih tendera za evaluaciju."
        }

        // 🔹 Tender bez ponuda
        [Test]
        public void EvaluirajTendere_TenderBezPonuda()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 1,
                Naziv = "IT Oprema",
                DatumObjave = DateTime.Now.AddDays(-1),
                RokPrijave = DateTime.Now.AddDays(1),
                DatumZavrsetka = DateTime.Now.AddDays(10),
                ProcijenjenaVrijednost = 10000
            });

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Nema ponuda za ovaj tender."
        }

        // 🔹 Tender još nije aktivan
        [Test]
        public void EvaluirajTendere_TenderJosNijeAktivan()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 2,
                Naziv = "Građevina",
                DatumObjave = DateTime.Now.AddDays(5), // budućnost
                RokPrijave = DateTime.Now.AddDays(10),
                DatumZavrsetka = DateTime.Now.AddDays(20),
                ProcijenjenaVrijednost = 50000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 2, Ponudjac = "Firma A", Iznos = 40000, DatumPredaje = DateTime.Now },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Tender još nije aktivan."
        }

        // 🔹 Tender otvoren za prijave
        [Test]
        public void EvaluirajTendere_TenderOtvoren()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 3,
                Naziv = "IT Servisi",
                DatumObjave = DateTime.Now.AddDays(-1),
                RokPrijave = DateTime.Now.AddDays(5),
                DatumZavrsetka = DateTime.Now.AddDays(10),
                ProcijenjenaVrijednost = 10000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 3, Ponudjac = "Firma B", Iznos = 8000, DatumPredaje = DateTime.Now },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Tender je trenutno otvoren za prijave."
        }

        // 🔹 Tender u evaluaciji (rok za prijave istekao)
        [Test]
        public void EvaluirajTendere_TenderUEvaluaciji()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 4,
                Naziv = "Projekt X",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-1), // istekao
                DatumZavrsetka = DateTime.Now.AddDays(5),
                ProcijenjenaVrijednost = 20000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 4, Ponudjac = "Firma C", Iznos = 15000, DatumPredaje = DateTime.Now.AddDays(-2) },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Rok za prijave je istekao, tender u fazi evaluacije."
        }

        // 🔹 Tender završen
        [Test]
        public void EvaluirajTendere_TenderZavrsen()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 5,
                Naziv = "Projekt Y",
                DatumObjave = DateTime.Now.AddDays(-20),
                RokPrijave = DateTime.Now.AddDays(-10),
                DatumZavrsetka = DateTime.Now.AddDays(-1),
                ProcijenjenaVrijednost = 30000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 5, Ponudjac = "Firma D", Iznos = 25000, DatumPredaje = DateTime.Now.AddDays(-15) },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Tender je završen — počinje analiza ponuda..."
        }

        // 🔹 Najbolja ponuda negativna
        [Test]
        public void EvaluirajTendere_NajboljaPonudaNegativna()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 6,
                Naziv = "Projekt Negativni",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(5),
                ProcijenjenaVrijednost = 10000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 6, Ponudjac = "Firma E", Iznos = -500, DatumPredaje = DateTime.Now.AddDays(-5) },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Upozorenje: Ponuda ima negativan iznos!"
        }

        // 🔹 Najbolja ponuda nul
        [Test]
        public void EvaluirajTendere_NajboljaPonudaNula()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 7,
                Naziv = "Projekt Nula",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(5),
                ProcijenjenaVrijednost = 10000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 7, Ponudjac = "Firma F", Iznos = 0, DatumPredaje = DateTime.Now.AddDays(-5) },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Ponuda sa nulom iznosa nije validna!"
        }

        // 🔹 Najbolja ponuda previsoka
        [Test]
        public void EvaluirajTendere_NajboljaPonudaPrevisoka()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 8,
                Naziv = "Projekt Previsoko",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(5),
                ProcijenjenaVrijednost = 10000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 8, Ponudjac = "Firma G", Iznos = 15000, DatumPredaje = DateTime.Now.AddDays(-5) },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Ponuda premašuje vrijednost tendera..."
        }

        // 🔹 Najbolja ponuda sumnjivo niska
        [Test]
        public void EvaluirajTendere_NajboljaPonudaSumnjivoNiska()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 9,
                Naziv = "Projekt Nisko",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(5),
                ProcijenjenaVrijednost = 10000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 9, Ponudjac = "Firma H", Iznos = 500, DatumPredaje = DateTime.Now.AddDays(-5) },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Ponuda je sumnjivo niska!"
        }

        // 🔹 Najbolja ponuda validna
        [Test]
        public void EvaluirajTendere_NajboljaPonudaValidna()
        {
            tenderManager.DodajTender(new Tender
            {
                Id = 10,
                Naziv = "Projekt Validno",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(5),
                ProcijenjenaVrijednost = 10000
            });

            ponudaManager.DodajPonudu(
                new Ponuda { TenderId = 10, Ponudjac = "Firma I", Iznos = 7000, DatumPredaje = DateTime.Now.AddDays(-5) },
                tenderManager
            );

            tenderManager.EvaluirajTendereIPonude(ponudaManager);
            // Ručna provjera: "Najbolja ponuda: Firma I, Iznos: 7000"
        }

        [Test]
        public void EvaluirajTendere_PerformanceTest()
        {
            // Priprema velikog broja podataka
            for (int i = 0; i < 100; i++)
            {
                tenderManager.DodajTender(new Tender
                {
                    Id = i,
                    Naziv = $"Tender {i}",
                    DatumObjave = DateTime.Now.AddDays(-10),
                    RokPrijave = DateTime.Now.AddDays(-5),
                    DatumZavrsetka = DateTime.Now.AddDays(5),
                    ProcijenjenaVrijednost = 10000
                });

                ponudaManager.DodajPonudu(
                    new Ponuda
                    {
                        TenderId = i,
                        Ponudjac = $"Firma {i}",
                        Iznos = 5000 + i,
                        DatumPredaje = DateTime.Now.AddDays(-6)
                    },
                    tenderManager
                );
            }

            int brojIzvrsavanja = 10000;

            // MJERENJE MEMORIJE PRIJE
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long memorijaPrije = GC.GetTotalMemory(true);

            // MJERENJE VREMENA
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            for (int i = 0; i < brojIzvrsavanja; i++)
            {
                tenderManager.EvaluirajTendereIPonude(ponudaManager);
            }

            stopwatch.Stop();

            long memorijaPoslije = GC.GetTotalMemory(true);

            TestContext.WriteLine($"Broj izvršavanja: {brojIzvrsavanja}");
            TestContext.WriteLine($"Vrijeme izvršavanja: {stopwatch.ElapsedMilliseconds} ms");
            TestContext.WriteLine($"Alocirana memorija: {memorijaPoslije - memorijaPrije} bajta");

        }

    }
}
