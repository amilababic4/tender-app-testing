using System;
using Xunit;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Tests.Helpers;

namespace AplikacijaZaTendere_tim3.Tests
{
    public class PonudaManagerDeadlineTests
    {
        [Fact(DisplayName = "DodajPonudu_Throws_WhenAfterDeadline")]
        public void DodajPonudu_Throws_WhenAfterDeadline()
        {
            var pm = new PonudaManager();
            var tm = new TenderManager();

            var tender = new Tender
            {
                Id = 100,
                Naziv = "T",
                Kategorija = "K",
                ProcijenjenaVrijednost = 1000,
                DatumObjave = DateTime.Now.AddDays(-5),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(5)
            };

            ReflectionHelpers.AddTenderToManager(tm, tender);

            var ponuda = new Ponuda
            {
                Id = 1,
                TenderId = 100,
                Ponudjac = "Firma",
                Iznos = 500,
                DatumPredaje = DateTime.Now // poslije roka
            };

            var ex = Assert.Throws<Exception>(() => pm.DodajPonudu(ponuda, tm));
            Assert.Equal("Ponuda predana nakon isteka roka", ex.Message);
        }


        [Fact(DisplayName = "DodajPonudu_Throws_WhenTenderIsClosed")]
        public void DodajPonudu_Throws_WhenTenderIsClosed()
        {
            var pm = new PonudaManager();
            var tm = new TenderManager();

            var tender = new Tender
            {
                Id = 200,
                Naziv = "TT",
                Status = "Zatvoren",
                Kategorija = "X",
                ProcijenjenaVrijednost = 2000,
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-5),
                DatumZavrsetka = DateTime.Now.AddDays(-1)
            };

            ReflectionHelpers.AddTenderToManager(tm, tender);

            var ponuda = new Ponuda
            {
                Id = 2,
                TenderId = 200,
                Ponudjac = "Firma",
                Iznos = 900,
                DatumPredaje = DateTime.Now.AddDays(-6)
            };

            var ex = Assert.Throws<Exception>(() => pm.DodajPonudu(ponuda, tm));
            Assert.Equal("Tender je zatvoren – prijave nisu moguće", ex.Message);
        }


        [Fact(DisplayName = "DodajPonudu_HappyPath_WhenBeforeDeadline")]
        public void DodajPonudu_HappyPath_WhenBeforeDeadline()
        {
            var pm = new PonudaManager();
            var tm = new TenderManager();

            var tender = new Tender
            {
                Id = 300,
                Naziv = "T3",
                Kategorija = "K",
                ProcijenjenaVrijednost = 3000,
                DatumObjave = DateTime.Now.AddDays(-5),
                RokPrijave = DateTime.Now.AddDays(3),
                DatumZavrsetka = DateTime.Now.AddDays(10),
                Status = "Otvoren"
            };

            ReflectionHelpers.AddTenderToManager(tm, tender);

            var ponuda = new Ponuda
            {
                Id = 3,
                TenderId = 300,
                Ponudjac = "AAA",
                Iznos = 1000,
                DatumPredaje = DateTime.Now
            };

            pm.DodajPonudu(ponuda, tm);

            var list = pm.PregledPonudaZaTender(300);
            Assert.Single(list);
        }
    }
}
