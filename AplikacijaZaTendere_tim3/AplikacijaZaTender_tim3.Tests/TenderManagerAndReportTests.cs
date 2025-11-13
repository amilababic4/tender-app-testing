using System;
using System.IO;
using System.Linq;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Services;
using AplikacijaZaTendere_tim3.Tests.Helpers;
using Xunit;
using AplikacijaZaTendere_tim3;

namespace AplikacijaZaTendere.Tests
{
    public class TenderManagerAndReportTests
    {
        [Fact(DisplayName = "NadjiTenderPoId_ReturnsTender_WhenExists")]
        public void NadjiTenderPoId_ReturnsTender_WhenExists()
        {
            // Arrange
            var tm = new TenderManager();
            var tender = new Tender { Id = 500, Naziv = "Tnaz", ProcijenjenaVrijednost = 1000, DatumObjave = DateTime.Now, RokPrijave = DateTime.Now.AddDays(3), DatumZavrsetka = DateTime.Now.AddDays(10), Kategorija = "K" };
            ReflectionHelpers.AddTenderToManager(tm, tender);

            // Act
            var found = tm.NadjiTenderPoId(500);

            // Assert
            Assert.NotNull(found);
            Assert.Equal("Tnaz", found.Naziv);
        }

        [Fact(DisplayName = "PretraziTenderPoNazivu_ReturnsMatches_CaseInsensitive")]
        public void PretraziTenderPoNazivu_ReturnsMatches_CaseInsensitive()
        {
            // Arrange
            var tm = new TenderManager();
            ReflectionHelpers.AddTenderToManager(tm, new Tender { Id = 600, Naziv = "Projekt ABC", ProcijenjenaVrijednost = 100, DatumObjave = DateTime.Now, RokPrijave = DateTime.Now, DatumZavrsetka = DateTime.Now.AddDays(1), Kategorija = "K" });

            // Act
            var result = tm.PretraziTenderPoNazivu("projekt");

            // Assert
            Assert.Single(result);
        }

        [Fact(DisplayName = "GenerisiIzvjestaj_PrintsSummary_WhenTendersExist")]
        public void GenerisiIzvjestaj_PrintsSummary_WhenTendersExist()
        {
            // Arrange
            var tm = new TenderManager();
            ReflectionHelpers.AddTenderToManager(tm, new Tender { Id = 700, Naziv = "T1", ProcijenjenaVrijednost = 1000, DatumObjave = DateTime.Now.AddDays(-2), RokPrijave = DateTime.Now.AddDays(1), DatumZavrsetka = DateTime.Now.AddDays(5), Kategorija = "A" });
            ReflectionHelpers.AddTenderToManager(tm, new Tender { Id = 701, Naziv = "T2", ProcijenjenaVrijednost = 5000, DatumObjave = DateTime.Now.AddDays(-10), RokPrijave = DateTime.Now.AddDays(-1), DatumZavrsetka = DateTime.Now.AddDays(1), Kategorija = "B" });

            var svc = new IzvjestajService(tm);

            var sw = new StringWriter();
            Console.SetOut(sw);

            // Act
            svc.GenerisiIzvjestaj();
            var output = sw.ToString();

            // Assert - provjeri da su neki ključni dijelovi u outputu
            Assert.Contains("=== Izvještaj o tenderima ===", output);
            Assert.Contains("Ukupan broj tendera: 2", output);
            Assert.Contains("Prosječna procijenjena vrijednost", output);
        }

        [Fact(DisplayName = "GenerisiIzvjestaj_PrintsMessage_WhenNoTendersExist")]
        public void GenerisiIzvjestaj_PrintsMessage_WhenNoTendersExist()
        {
            var tm = new TenderManager(); // prazna lista tendera
            var svc = new IzvjestajService(tm);

            var sw = new StringWriter();
            Console.SetOut(sw);

            svc.GenerisiIzvjestaj(); // sada se izvršava if(tenders == null || !tenders.Any())
            var output = sw.ToString();

            Assert.Contains("Nema dostupnih tendera za izvještaj", output);
        }


    }
}
