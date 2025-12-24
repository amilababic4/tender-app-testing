using System;
using System.IO;
using System.Linq;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Tests.Helpers;
using NUnit.Framework;

namespace AplikacijaZaTendere_tim3.Tests
{
    [TestFixture]
    public class TenderAdvancedLogicTests
    {
        [Test]
        [TestCase(TestName = "NaprednaPretraga_FiltersAndSorts_ByMultipleCriteria")]
        public void NaprednaPretraga_FiltersAndSorts_ByMultipleCriteria()
        {
            // Arrange
            var tm = new TenderManager();

            var t1 = new Tender
            {
                Id = 1,
                Naziv = "Mostogradnja",
                Kategorija = "Gradnja",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(5),
                DatumZavrsetka = DateTime.Now.AddDays(10),
                ProcijenjenaVrijednost = 1000
            };
            var t2 = new Tender
            {
                Id = 2,
                Naziv = "Asfaltiranje",
                Kategorija = "Gradnja",
                DatumObjave = DateTime.Now.AddDays(-20),
                RokPrijave = DateTime.Now.AddDays(-2),
                DatumZavrsetka = DateTime.Now.AddDays(1),
                ProcijenjenaVrijednost = 5000
            };
            var t3 = new Tender
            {
                Id = 3,
                Naziv = "Software",
                Kategorija = "IT",
                DatumObjave = DateTime.Now.AddDays(-3),
                RokPrijave = DateTime.Now.AddDays(2),
                DatumZavrsetka = DateTime.Now.AddDays(4),
                ProcijenjenaVrijednost = 8000
            };

            ReflectionHelpers.AddTenderToManager(tm, t1);
            ReflectionHelpers.AddTenderToManager(tm, t2);
            ReflectionHelpers.AddTenderToManager(tm, t3);

            // Act
            var result = tm.NaprednaPretraga(
                naziv: "a",
                kategorija: "Gradnja",
                datumObjaveOd: DateTime.Now.AddDays(-30),
                datumObjaveDo: DateTime.Now,
                minVrijednost: 500,
                maxVrijednost: 6000,
                status: "aktivan",
                sortirajPo: "vrijednost"
            );

            // Assert
            Assert.IsTrue(result.All(t => t.Kategorija == "Gradnja"));
            Assert.IsTrue(result.All(t => t.ProcijenjenaVrijednost <= 6000));
            Assert.AreEqual(
                result.OrderByDescending(t => t.ProcijenjenaVrijednost).Select(x => x.Id),
                result.Select(x => x.Id)
            );
        }

        [Test]
        [TestCase(TestName = "EvaluirajTendereIPonude_PrintsExpectedMessages_ForVariousStates")]
        public void EvaluirajTendereIPonude_PrintsExpectedMessages_ForVariousStates()
        {
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var tenderZavrsen = new Tender
            {
                Id = 10,
                Naziv = "Zavrsen",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-5),
                DatumZavrsetka = DateTime.Now.AddDays(-1),
                ProcijenjenaVrijednost = 1000,
                Kategorija = "A"
            };
            ReflectionHelpers.AddTenderToManager(tm, tenderZavrsen);

            ReflectionHelpers.AddPonudaToManager(pm, new Ponuda
            {
                Id = 1,
                TenderId = 10,
                Ponudjac = "FirmaX",
                Iznos = 900,
                DatumPredaje = DateTime.Now.AddDays(-6)
            });
            ReflectionHelpers.AddPonudaToManager(pm, new Ponuda
            {
                Id = 2,
                TenderId = 10,
                Ponudjac = "FirmaY",
                Iznos = 1100,
                DatumPredaje = DateTime.Now.AddDays(-3)
            });

            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.EvaluirajTendereIPonude(pm);
            var output = sw.ToString();

            Assert.That(output, Does.Contain("Tender je završen"));
            Assert.That(output, Does.Contain("Najbolja ponuda: FirmaX"));
            Assert.That(output, Does.Contain("premašuje budžet tendera"));
            Assert.That(output, Does.Contain("Evaluacija završena"));
        }

        [Test]
        [TestCase(TestName = "EvaluirajTendereIPonude_OpensTender_NotFinished")]
        public void EvaluirajTendereIPonude_OpensTender_NotFinished()
        {
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var tenderOtvoren = new Tender
            {
                Id = 20,
                Naziv = "OtvorenTender",
                DatumObjave = DateTime.Now.AddDays(-1),
                RokPrijave = DateTime.Now.AddDays(5),
                DatumZavrsetka = DateTime.Now.AddDays(10),
                ProcijenjenaVrijednost = 1000,
                Kategorija = "B"
            };
            ReflectionHelpers.AddTenderToManager(tm, tenderOtvoren);

            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.EvaluirajTendereIPonude(pm);
            var output = sw.ToString();

            Assert.That(output, Does.Contain("Tender još nije završen").IgnoreCase);
        }

        [Test]
        [TestCase(TestName = "EvaluirajTendereIPonude_NoOffers")]
        public void EvaluirajTendereIPonude_NoOffers()
        {
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var tender = new Tender
            {
                Id = 30,
                Naziv = "ZavrsenBezPonuda",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-5),
                DatumZavrsetka = DateTime.Now.AddDays(-1),
                ProcijenjenaVrijednost = 5000,
                Kategorija = "C"
            };
            ReflectionHelpers.AddTenderToManager(tm, tender);

            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.EvaluirajTendereIPonude(pm);
            var output = sw.ToString();

            Assert.That(output, Does.Contain("Nema ponuda za tender").IgnoreCase);
        }

        [Test]
        [TestCase(TestName = "EvaluirajTendereIPonude_AllOffersInvalid")]
        public void EvaluirajTendereIPonude_AllOffersInvalid()
        {
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var tender = new Tender
            {
                Id = 40,
                Naziv = "ZavrsenSveNevalidno",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-5),
                DatumZavrsetka = DateTime.Now.AddDays(-1),
                ProcijenjenaVrijednost = 2000,
                Kategorija = "D"
            };
            ReflectionHelpers.AddTenderToManager(tm, tender);

            ReflectionHelpers.AddPonudaToManager(pm, new Ponuda
            {
                Id = 1,
                TenderId = 40,
                Ponudjac = "FirmaX",
                Iznos = 1500,
                DatumPredaje = DateTime.Now.AddDays(-2)
            });
            ReflectionHelpers.AddPonudaToManager(pm, new Ponuda
            {
                Id = 2,
                TenderId = 40,
                Ponudjac = "FirmaY",
                Iznos = 1800,
                DatumPredaje = DateTime.Now.AddDays(-1)
            });

            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.EvaluirajTendereIPonude(pm);
            var output = sw.ToString();

            Assert.That(output, Does.Contain("Sve ponude za tender su nevažeće").IgnoreCase);
        }

        [Test]
        [TestCase(TestName = "EvaluirajTendereIPonude_MultipleValidOffers")]
        public void EvaluirajTendereIPonude_MultipleValidOffers()
        {
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var tender = new Tender
            {
                Id = 50,
                Naziv = "ZavrsenValidnePonude",
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-5),
                DatumZavrsetka = DateTime.Now.AddDays(-1),
                ProcijenjenaVrijednost = 5000,
                Kategorija = "E"
            };
            ReflectionHelpers.AddTenderToManager(tm, tender);

            ReflectionHelpers.AddPonudaToManager(pm, new Ponuda
            {
                Id = 1,
                TenderId = 50,
                Ponudjac = "FirmaA",
                Iznos = 3000,
                DatumPredaje = DateTime.Now.AddDays(-6)
            });
            ReflectionHelpers.AddPonudaToManager(pm, new Ponuda
            {
                Id = 2,
                TenderId = 50,
                Ponudjac = "FirmaB",
                Iznos = 2500,
                DatumPredaje = DateTime.Now.AddDays(-6)
            });

            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.EvaluirajTendereIPonude(pm);
            var output = sw.ToString();

            Assert.That(output, Does.Contain("Najbolja ponuda: FirmaB"));
        }
    }
}
