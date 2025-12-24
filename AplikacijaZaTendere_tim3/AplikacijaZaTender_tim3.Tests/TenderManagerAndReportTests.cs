using AplikacijaZaTendere_tim3;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Services;
using NUnit.Framework;
using System;

namespace AplikacijaZaTender_tim3.Tests
{
    [TestFixture]
    public class GenerisiDetaljanIzvjestajTests
    {
        private IzvjestajService _izvjestajService;

        [SetUp]
        public void SetUp()
        {
            // IzvjestajService prima TenderManager u konstruktoru
            var tm = new TenderManager();
            _izvjestajService = new IzvjestajService(tm);
        }

        [Test]
        public void GenerisiDetaljanIzvjestaj_ThrowsException_WhenTenderIsNull()
        {
            Assert.Throws<ArgumentNullException>(() =>
                _izvjestajService.GenerisiDetaljanIzvjestaj(null)
            );
        }

        [Test]
        public void GenerisiDetaljanIzvjestaj_IncludesBasicTenderData()
        {
            var tender = new Tender
            {
                Id = 1,
                Naziv = "Test tender",
                Opis = "Opis testa",
                Kategorija = "IT",
                ProcijenjenaVrijednost = 8000,
                DatumObjave = new DateTime(2025, 1, 1),
                RokPrijave = new DateTime(2025, 1, 10),
                DatumZavrsetka = new DateTime(2025, 1, 20),
                Status = "Otvoren"
            };

            var result = _izvjestajService.GenerisiDetaljanIzvjestaj(tender);

            Assert.That(result, Does.Contain("DETALJAN IZVJEŠTAJ O TENDERU"));
            Assert.That(result, Does.Contain("ID tendera: 1"));
            Assert.That(result, Does.Contain("Naziv: Test tender"));
            Assert.That(result, Does.Contain("Opis: Opis testa"));
            Assert.That(result, Does.Contain("Kategorija: IT"));
        }

        [Test]
        public void GenerisiDetaljanIzvjestaj_StatusOtvoren_PrijaveUToku()
        {
            var tender = new Tender
            {
                Id = 2,
                Naziv = "Otvoren tender",
                Status = "Otvoren",
                ProcijenjenaVrijednost = 9000,
                DatumObjave = DateTime.Now.AddDays(-2),
                RokPrijave = DateTime.Now.AddDays(5),
                DatumZavrsetka = DateTime.Now.AddDays(10)
            };

            var result = _izvjestajService.GenerisiDetaljanIzvjestaj(tender);

            Assert.That(result, Does.Contain("Status: Otvoren ⏳"));
        }

        [Test]
        public void GenerisiDetaljanIzvjestaj_StatusOtvoren_RokIstekao()
        {
            var tender = new Tender
            {
                Id = 3,
                Naziv = "Otvoren ali istekao",
                Status = "Otvoren",
                ProcijenjenaVrijednost = 9000,
                DatumObjave = DateTime.Now.AddDays(-10),
                RokPrijave = DateTime.Now.AddDays(-1),
                DatumZavrsetka = DateTime.Now.AddDays(5)
            };

            var result = _izvjestajService.GenerisiDetaljanIzvjestaj(tender);

            Assert.That(result, Does.Contain("rok istekao"));
        }

        [Test]
        public void GenerisiDetaljanIzvjestaj_StatusZatvoren()
        {
            var tender = new Tender
            {
                Id = 4,
                Naziv = "Zatvoren tender",
                Status = "Zatvoren",
                ProcijenjenaVrijednost = 15000,
                DatumObjave = DateTime.Now.AddDays(-20),
                RokPrijave = DateTime.Now.AddDays(-10),
                DatumZavrsetka = DateTime.Now.AddDays(-1)
            };

            var result = _izvjestajService.GenerisiDetaljanIzvjestaj(tender);

            Assert.That(result, Does.Contain("Status: Zatvoren 🔒"));
        }

        [TestCase(5000, "NISKA")]
        [TestCase(20000, "SREDNJA")]
        [TestCase(100000, "VISOKA")]
        public void GenerisiDetaljanIzvjestaj_AnalizaVrijednosti(
            decimal vrijednost,
            string ocekivaniTekst)
        {
            var tender = new Tender
            {
                Id = 5,
                Naziv = "Vrijednosni test",
                Status = "Otvoren",
                ProcijenjenaVrijednost = vrijednost,
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now.AddDays(10),
                DatumZavrsetka = DateTime.Now.AddDays(20)
            };

            var result = _izvjestajService.GenerisiDetaljanIzvjestaj(tender);

            Assert.That(result, Does.Contain(ocekivaniTekst));
        }

        [TestCase(3, "Kratak")]
        [TestCase(14, "Standardan")]
        [TestCase(60, "Dug")]
        public void GenerisiDetaljanIzvjestaj_VremenskaAnaliza(
            int trajanjeUDanima,
            string ocekivaniOpis)
        {
            var tender = new Tender
            {
                Id = 6,
                Naziv = "Rok test",
                Status = "Otvoren",
                ProcijenjenaVrijednost = 12000,
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now.AddDays(trajanjeUDanima),
                DatumZavrsetka = DateTime.Now.AddDays(trajanjeUDanima + 5)
            };

            var result = _izvjestajService.GenerisiDetaljanIzvjestaj(tender);

            Assert.That(result, Does.Contain(ocekivaniOpis));
        }
    }
}
