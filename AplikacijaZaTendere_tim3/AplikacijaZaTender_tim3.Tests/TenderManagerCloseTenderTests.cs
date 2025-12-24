using System;
using System.Linq;
using NUnit.Framework;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Tests.Helpers;

namespace AplikacijaZaTendere_tim3.Tests
{
    [TestFixture]
    public class TenderManagerCloseTenderTests
    {
        [Test]
        [TestCase(TestName = "ZatvoriTender_HappyPath_ClosesTender")]
        public void ZatvoriTender_HappyPath_ClosesTender()
        {
            // Arrange
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var tender = new Tender
            {
                Id = 1,
                Naziv = "T",
                Kategorija = "K",
                ProcijenjenaVrijednost = 1000,
                DatumObjave = DateTime.Now.AddDays(-5),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(1)
            };

            ReflectionHelpers.AddTenderToManager(tm, tender);

            // Act
            tm.ZatvoriTender(1, pm);

            // Assert
            var found = tm.NadjiTenderPoId(1);
            Assert.AreEqual("Zatvoren", found.Status);
        }

        [Test]
        [TestCase(TestName = "ZatvoriTender_Throws_WhenTenderNotFound")]
        public void ZatvoriTender_Throws_WhenTenderNotFound()
        {
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var ex = Assert.Throws<Exception>(() => tm.ZatvoriTender(99, pm));
            Assert.AreEqual("Tender ne postoji", ex.Message);
        }

        [Test]
        [TestCase(TestName = "ZatvoriTender_RemovesLateOffers")]
        public void ZatvoriTender_RemovesLateOffers()
        {
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var tender = new Tender
            {
                Id = 2,
                Naziv = "T2",
                Kategorija = "K",
                ProcijenjenaVrijednost = 2000,
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-2),
                DatumZavrsetka = DateTime.Now.AddDays(5)
            };

            ReflectionHelpers.AddTenderToManager(tm, tender);

            ReflectionHelpers.AddPonudaToManager(pm, new Ponuda
            {
                Id = 10,
                TenderId = 2,
                Ponudjac = "A",
                Iznos = 500,
                DatumPredaje = DateTime.Now.AddDays(-3)
            });

            ReflectionHelpers.AddPonudaToManager(pm, new Ponuda
            {
                Id = 11,
                TenderId = 2,
                Ponudjac = "B",
                Iznos = 800,
                DatumPredaje = DateTime.Now.AddDays(+1) // kasni
            });

            // Act
            tm.ZatvoriTender(2, pm);

            // Assert — samo prva ponuda ostaje
            var offers = pm.PregledPonudaZaTender(2);
            Assert.That(offers, Has.Exactly(1).Items);
            Assert.AreEqual(10, offers[0].Id);
        }

        [Test]
        [TestCase(TestName = "ZatvoriTender_Throws_WhenAlreadyClosed")]
        public void ZatvoriTender_Throws_WhenAlreadyClosed()
        {
            var tm = new TenderManager();
            var pm = new PonudaManager();

            var tender = new Tender
            {
                Id = 3,
                Naziv = "T3",
                Status = "Zatvoren",
                Kategorija = "K",
                ProcijenjenaVrijednost = 3000,
                DatumObjave = DateTime.Now.AddDays(-5),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(1)
            };

            ReflectionHelpers.AddTenderToManager(tm, tender);

            var ex = Assert.Throws<Exception>(() => tm.ZatvoriTender(3, pm));
            Assert.AreEqual("Tender je već zatvoren", ex.Message);
        }
    }
}
