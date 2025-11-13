using System;
using System.IO;
using System.Linq;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Tests.Helpers;
using Xunit;

namespace AplikacijaZaTendere_tim3.Tests
{
    public class TenderAdvancedLogicTests
    {
        [Fact(DisplayName = "NaprednaPretraga_FiltersAndSorts_ByMultipleCriteria")]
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
            Assert.True(result.All(t => t.Kategorija == "Gradnja"));
            Assert.True(result.All(t => t.ProcijenjenaVrijednost <= 6000));
            Assert.Equal(result.OrderByDescending(t => t.ProcijenjenaVrijednost).Select(x => x.Id), result.Select(x => x.Id));
        }

        [Fact(DisplayName = "EvaluirajTendereIPonude_PrintsExpectedMessages_ForVariousStates")]
        public void EvaluirajTendereIPonude_PrintsExpectedMessages_ForVariousStates()
        {
            // Arrange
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

            // ponude za tender: jedna validna, jedna poslije roka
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

            // Act
            tm.EvaluirajTendereIPonude(pm);
            var output = sw.ToString();

            // Assert
            Assert.Contains("Tender je završen", output);
            Assert.Contains("Najbolja ponuda: FirmaX", output);
            Assert.Contains("premašuje budžet tendera", output);
            Assert.Contains("Evaluacija završena", output);
        }
    }
}
