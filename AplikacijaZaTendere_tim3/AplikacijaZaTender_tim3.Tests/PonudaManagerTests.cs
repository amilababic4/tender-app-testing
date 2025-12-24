using System;
using System.Linq;
using NUnit.Framework;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Tests.Helpers;

namespace AplikacijaZaTendere_tim3.Tests
{
    [TestFixture]
    public class PonudaManagerTests
    {
        // HappyPath
        [Test]
        public void DodajPonudu_HappyPath_AddsPonudaWhenTenderExists()
        {
            var ponudaManager = new PonudaManager();
            var tenderManager = new TenderManager();

            var tender = new Tender
            {
                Id = 100,
                Naziv = "T1",
                ProcijenjenaVrijednost = 10000,
                DatumObjave = DateTime.Now.AddDays(-5),
                RokPrijave = DateTime.Now.AddDays(5),
                DatumZavrsetka = DateTime.Now.AddDays(10),
                Kategorija = "K"
            };

            ReflectionHelpers.AddTenderToManager(tenderManager, tender);

            var p = new Ponuda
            {
                Id = 1,
                TenderId = 100,
                Ponudjac = "FirmaA",
                Iznos = 500m,
                DatumPredaje = DateTime.Now
            };

            ponudaManager.DodajPonudu(p, tenderManager);

            var sve = ponudaManager.DohvatiSvePonude();
            Assert.That(sve.Any(x => x.Id == 1 && x.TenderId == 100), Is.True);
        }

        [Test]
        public void DodajPonudu_Throws_WhenTenderDoesNotExist()
        {
            var ponudaManager = new PonudaManager();
            var tenderManager = new TenderManager();

            var p = new Ponuda
            {
                Id = 2,
                TenderId = 999,
                Ponudjac = "FirmaB",
                Iznos = 100m,
                DatumPredaje = DateTime.Now
            };

            var ex = Assert.Throws<Exception>(() => ponudaManager.DodajPonudu(p, tenderManager));
            Assert.That(ex!.Message, Is.EqualTo("Tender ne postoji"));
        }

        [Test]
        public void DodajPonudu_Throws_WhenIznosNonPositive()
        {
            var ponudaManager = new PonudaManager();
            var tenderManager = new TenderManager();

            var tender = new Tender
            {
                Id = 101,
                Naziv = "T2",
                ProcijenjenaVrijednost = 1000,
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now.AddDays(1),
                DatumZavrsetka = DateTime.Now.AddDays(2),
                Kategorija = "K"
            };

            ReflectionHelpers.AddTenderToManager(tenderManager, tender);

            var p = new Ponuda
            {
                Id = 3,
                TenderId = 101,
                Ponudjac = "FirmaC",
                Iznos = 0m,
                DatumPredaje = DateTime.Now
            };

            var ex = Assert.Throws<Exception>(() => ponudaManager.DodajPonudu(p, tenderManager));
            Assert.That(ex!.Message, Is.EqualTo("Iznos mora biti pozitivan"));
        }

        [Test]
        public void IzmijeniPonudu_HappyPath_UpdatesWhenOwner()
        {
            var ponudaManager = new PonudaManager();

            var existing = new Ponuda
            {
                Id = 10,
                TenderId = 50,
                Ponudjac = "owner",
                Iznos = 1000m,
                DatumPredaje = DateTime.Now.AddDays(-2)
            };

            ReflectionHelpers.AddPonudaToManager(ponudaManager, existing);

            var updated = new Ponuda
            {
                Id = 10,
                TenderId = 50,
                Ponudjac = "owner",
                Iznos = 1200m,
                DatumPredaje = DateTime.Now
            };

            ponudaManager.IzmijeniPonudu(updated, "owner");

            var p = ponudaManager.DohvatiSvePonude().First(x => x.Id == 10);
            Assert.That(p.Iznos, Is.EqualTo(1200m));
            Assert.That((DateTime.Now - p.DatumPredaje).TotalSeconds, Is.LessThan(5));
        }

        [Test]
        public void IzmijeniPonudu_Throws_WhenNotOwner()
        {
            var ponudaManager = new PonudaManager();

            var existing = new Ponuda
            {
                Id = 11,
                TenderId = 51,
                Ponudjac = "owner",
                Iznos = 1000m,
                DatumPredaje = DateTime.Now.AddDays(-2)
            };

            ReflectionHelpers.AddPonudaToManager(ponudaManager, existing);

            var updated = new Ponuda
            {
                Id = 11,
                TenderId = 51,
                Ponudjac = "owner",
                Iznos = 1200m,
                DatumPredaje = DateTime.Now
            };

            var ex = Assert.Throws<Exception>(() => ponudaManager.IzmijeniPonudu(updated, "nemamPravo"));
            Assert.That(ex!.Message, Is.EqualTo("Ne možete izmijeniti tuđu ponudu!"));
        }

        [Test]
        public void ObrisiPonudu_HappyPath_RemovesWhenOwner()
        {
            var ponudaManager = new PonudaManager();

            var p = new Ponuda
            {
                Id = 20,
                TenderId = 55,
                Ponudjac = "X",
                Iznos = 200m,
                DatumPredaje = DateTime.Now
            };

            ReflectionHelpers.AddPonudaToManager(ponudaManager, p);

            ponudaManager.ObrisiPonudu(20, "X");

            Assert.That(ponudaManager.DohvatiSvePonude().Any(x => x.Id == 20), Is.False);
        }

        [Test]
        public void ObrisiPonudu_Throws_WhenNotOwner()
        {
            var ponudaManager = new PonudaManager();

            var p = new Ponuda
            {
                Id = 21,
                TenderId = 55,
                Ponudjac = "Y",
                Iznos = 200m,
                DatumPredaje = DateTime.Now
            };

            ReflectionHelpers.AddPonudaToManager(ponudaManager, p);

            var ex = Assert.Throws<Exception>(() => ponudaManager.ObrisiPonudu(21, "NetkoDrugi"));
            Assert.That(ex!.Message, Is.EqualTo("Ne možete obrisati tuđu ponudu!"));
        }

        // Data-driven test (NUnit)
        [TestCase("FirmaA")]
        [TestCase("firmaa")]
        public void PregledPonudaZaPonudjaca_DataDriven(string ponudjac)
        {
            var ponudaManager = new PonudaManager();

            ReflectionHelpers.AddPonudaToManager(ponudaManager,
                new Ponuda { Id = 30, TenderId = 100, Ponudjac = "FirmaA", Iznos = 100m, DatumPredaje = DateTime.Now });

            ReflectionHelpers.AddPonudaToManager(ponudaManager,
                new Ponuda { Id = 31, TenderId = 100, Ponudjac = "FirmaB", Iznos = 200m, DatumPredaje = DateTime.Now });

            var result = ponudaManager.PregledPonudaZaPonudjaca(ponudjac);

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Ponudjac, Is.EqualTo("FirmaA").IgnoreCase);
        }
    }
}
