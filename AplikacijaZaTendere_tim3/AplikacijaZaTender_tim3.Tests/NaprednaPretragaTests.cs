using NUnit.Framework;
using System;
using System.Linq;
using AplikacijaZaTendere_tim3;
using AplikacijaZaTendere_tim3.Models;

namespace AplikacijaZaTendere_tim3.Tests
{
    [TestFixture]
    public class NaprednaPretragaTests
    {
        private TenderManager manager;

        [SetUp]
        public void SetUp()
        {
            manager = new TenderManager();

            manager.DodajTender(new Tender
            {
                Id = 1,
                Naziv = "IT Oprema",
                Opis = "Računari i serveri",
                Kategorija = "IT",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(10),
                DatumZavrsetka = DateTime.Now.AddDays(20),
                ProcijenjenaVrijednost = 10000
            });

            manager.DodajTender(new Tender
            {
                Id = 2,
                Naziv = "Građevinski radovi",
                Opis = "Radovi na objektu",
                Kategorija = "Građevina",
                DatumObjave = DateTime.Now.AddDays(-30),
                RokPrijave = DateTime.Now.AddDays(-5),
                DatumZavrsetka = DateTime.Now.AddDays(-1),
                ProcijenjenaVrijednost = 50000
            });
        }

        // 🔹 LINE COVERAGE – svi if-ovi preskočeni
        [Test]
        public void NaprednaPretraga_BezParametara_VracaSveTendere()
        {
            var rezultat = manager.NaprednaPretraga();

            Assert.That(rezultat.Count, Is.EqualTo(2));
        }

        // 🔹 IF + BRANCH – naziv i kategorija
        [Test]
        public void NaprednaPretraga_FiltriranjePoNazivuIKategoriji()
        {
            var rezultat = manager.NaprednaPretraga(
                naziv: "IT",
                kategorija: "IT"
            );

            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat.First().Naziv, Is.EqualTo("IT Oprema"));
        }

        // 🔹 CONDITION + MC/DC – status = aktivan
        [Test]
        public void NaprednaPretraga_StatusAktivan_VracaAktivne()
        {
            var rezultat = manager.NaprednaPretraga(status: "aktivan");

            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat.First().Naziv, Is.EqualTo("IT Oprema"));
        }

        // 🔹 STATUS = zavrsen
        [Test]
        public void NaprednaPretraga_StatusZavrsen_VracaZavrsene()
        {
            var rezultat = manager.NaprednaPretraga(status: "zavrsen");

            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat.First().Naziv, Is.EqualTo("Građevinski radovi"));
        }

        // 🔹 SWITCH – sortiranje po vrijednosti
        [Test]
        public void NaprednaPretraga_SortiranjePoVrijednosti()
        {
            var rezultat = manager.NaprednaPretraga(sortirajPo: "vrijednost");

            Assert.That(
                rezultat[0].ProcijenjenaVrijednost,
                Is.GreaterThanOrEqualTo(rezultat[1].ProcijenjenaVrijednost)
            );
        }

        // 🔹 DEFAULT SWITCH GRANA
        [Test]
        public void NaprednaPretraga_NepoznatKriterijSortiranja_KoristiDefault()
        {
            var rezultat = manager.NaprednaPretraga(sortirajPo: "nepoznato");

            Assert.That(rezultat.Count, Is.EqualTo(2));
        }

        // 🔹 CONDITION + MC/DC – status = u toku
        [Test]
        public void NaprednaPretraga_StatusUToku_VracaUToku()
        {
            var rezultat = manager.NaprednaPretraga(status: "u toku");

            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat.First().Naziv, Is.EqualTo("IT Oprema"));
        }

        // 🔹 IF – datumObjaveOd i datumObjaveDo
        [Test]
        public void NaprednaPretraga_FiltriranjePoDatumuObjave()
        {
            var od = DateTime.Now.AddDays(-20);
            var doDatum = DateTime.Now.AddDays(-5);
            var rezultat = manager.NaprednaPretraga(datumObjaveOd: od, datumObjaveDo: doDatum);

            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat.First().Naziv, Is.EqualTo("IT Oprema"));
        }

        // 🔹 IF – rokPrijaveOd i rokPrijaveDo
        [Test]
        public void NaprednaPretraga_FiltriranjePoRokuPrijave()
        {
            var od = DateTime.Now.AddDays(-20);
            var doDatum = DateTime.Now.AddDays(5);
            var rezultat = manager.NaprednaPretraga(rokPrijaveOd: od, rokPrijaveDo: doDatum);

            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat.First().Naziv, Is.EqualTo("IT Oprema"));
        }

        // 🔹 IF – minVrijednost i maxVrijednost
        [Test]
        public void NaprednaPretraga_FiltriranjePoVrijednosti()
        {
            var rezultat = manager.NaprednaPretraga(minVrijednost: 20000, maxVrijednost: 60000);

            Assert.That(rezultat.Count, Is.EqualTo(1));
            Assert.That(rezultat.First().Naziv, Is.EqualTo("Građevinski radovi"));
        }

        // 🔹 SWITCH – sortiranje po naziv
        [Test]
        public void NaprednaPretraga_SortiranjePoNazivu()
        {
            var rezultat = manager.NaprednaPretraga(sortirajPo: "naziv");

            Assert.That(rezultat[0].Naziv, Is.EqualTo("Građevinski radovi"));
            Assert.That(rezultat[1].Naziv, Is.EqualTo("IT Oprema"));
        }

        // 🔹 SWITCH – sortiranje po datumObjave
        [Test]
        public void NaprednaPretraga_SortiranjePoDatumuObjave()
        {
            var rezultat = manager.NaprednaPretraga(sortirajPo: "datumobjave");

            Assert.That(rezultat[0].Naziv, Is.EqualTo("IT Oprema"));
            Assert.That(rezultat[1].Naziv, Is.EqualTo("Građevinski radovi"));
        }

        // 🔹 SWITCH – sortiranje po rokPrijave
        [Test]
        public void NaprednaPretraga_SortiranjePoRokuPrijave()
        {
            var rezultat = manager.NaprednaPretraga(sortirajPo: "rokprijave");

            Assert.That(rezultat[0].Naziv, Is.EqualTo("Građevinski radovi"));
            Assert.That(rezultat[1].Naziv, Is.EqualTo("IT Oprema"));
        }

        // 🔹 EDGE – kombinacija filtera koja ne vraća ništa
        [Test]
        public void NaprednaPretraga_FiltriranjeBezRezultata()
        {
            var rezultat = manager.NaprednaPretraga(naziv: "NePostoji");

            Assert.That(rezultat.Count, Is.EqualTo(0));
        }

        [Test]
        public void NaprednaPretraga_PerformanceTest()
        {
            // PRIPREMA VELIKE KOLIČINE PODATAKA
            for (int i = 0; i < 1000; i++)
            {
                manager.DodajTender(new Tender
                {
                    Id = i,
                    Naziv = $"Tender {i}",
                    Opis = "Test",
                    Kategorija = (i % 2 == 0) ? "IT" : "Građevina",
                    DatumObjave = DateTime.Now.AddDays(-20),
                    RokPrijave = DateTime.Now.AddDays(10),
                    DatumZavrsetka = DateTime.Now.AddDays(20),
                    ProcijenjenaVrijednost = 10000 + i
                });
            }

            int brojIzvrsavanja = 10000;

            // ČIŠĆENJE MEMORIJE
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long memorijaPrije = GC.GetTotalMemory(true);

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            for (int i = 0; i < brojIzvrsavanja; i++)
            {
                manager.NaprednaPretraga(
                    naziv: "Tender",
                    kategorija: "IT",
                    status: "aktivan",
                    sortirajPo: "vrijednost"
                );
            }

            stopwatch.Stop();

            long memorijaPoslije = GC.GetTotalMemory(true);

            TestContext.WriteLine($"Broj izvršavanja: {brojIzvrsavanja}");
            TestContext.WriteLine($"Vrijeme izvršavanja: {stopwatch.ElapsedMilliseconds} ms");
            TestContext.WriteLine($"Alocirana memorija: {memorijaPoslije - memorijaPrije} bajta");

            Assert.Pass("Performance test izvršen uspješno.");
        }


    }
}
