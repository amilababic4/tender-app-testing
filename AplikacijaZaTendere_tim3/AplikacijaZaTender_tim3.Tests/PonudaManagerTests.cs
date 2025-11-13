using System;
using System.Linq;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using AplikacijaZaTendere_tim3.Tests.Helpers;
using Xunit;
using AplikacijaZaTendere_tim3;

namespace AplikacijaZaTendere_tim3.Tests
{
    public class PonudaManagerTests
    {
        // Stereotip: HappyPath
        [Fact(DisplayName = "DodajPonudu_HappyPath_AddsPonudaWhenTenderExists")]
        public void DodajPonudu_HappyPath_AddsPonudaWhenTenderExists()
        {
            // Arrange
            var ponudaManager = new PonudaManager();
            var tenderManager = new TenderManager();
            var tender = new Tender { Id = 100, Naziv = "T1", ProcijenjenaVrijednost = 10000, DatumObjave = DateTime.Now.AddDays(-5), RokPrijave = DateTime.Now.AddDays(5), DatumZavrsetka = DateTime.Now.AddDays(10), Kategorija = "K" };
            ReflectionHelpers.AddTenderToManager(tenderManager, tender);

            var p = new Ponuda { Id = 1, TenderId = 100, Ponudjac = "FirmaA", Iznos = 500m, DatumPredaje = DateTime.Now };

            // Act
            ponudaManager.DodajPonudu(p, tenderManager);

            // Assert
            var sve = ponudaManager.DohvatiSvePonude();
            Assert.Contains(sve, x => x.Id == 1 && x.TenderId == 100);
        }

        // Stereotip: Exception
        [Fact(DisplayName = "DodajPonudu_Throws_WhenTenderDoesNotExist")]
        public void DodajPonudu_Throws_WhenTenderDoesNotExist()
        {
            // Arrange
            var ponudaManager = new PonudaManager();
            var tenderManager = new TenderManager();
            var p = new Ponuda { Id = 2, TenderId = 999, Ponudjac = "FirmaB", Iznos = 100m, DatumPredaje = DateTime.Now };

            // Act & Assert
            var ex = Assert.Throws<Exception>(() => ponudaManager.DodajPonudu(p, tenderManager));
            Assert.Equal("Tender ne postoji", ex.Message);
        }

        [Fact(DisplayName = "DodajPonudu_Throws_WhenIznosNonPositive")]
        public void DodajPonudu_Throws_WhenIznosNonPositive()
        {
            // Arrange
            var ponudaManager = new PonudaManager();
            var tenderManager = new TenderManager();
            var tender = new Tender { Id = 101, Naziv = "T2", ProcijenjenaVrijednost = 1000, DatumObjave = DateTime.Now, RokPrijave = DateTime.Now.AddDays(1), DatumZavrsetka = DateTime.Now.AddDays(2), Kategorija = "K" };
            ReflectionHelpers.AddTenderToManager(tenderManager, tender);

            var p = new Ponuda { Id = 3, TenderId = 101, Ponudjac = "FirmaC", Iznos = 0m, DatumPredaje = DateTime.Now };

            var ex = Assert.Throws<Exception>(() => ponudaManager.DodajPonudu(p, tenderManager));
            Assert.Equal("Iznos mora biti pozitivan", ex.Message);
        }

        [Fact(DisplayName = "IzmijeniPonudu_HappyPath_UpdatesWhenOwner")]
        public void IzmijeniPonudu_HappyPath_UpdatesWhenOwner()
        {
            // Arrange
            var ponudaManager = new PonudaManager();
            var existing = new Ponuda { Id = 10, TenderId = 50, Ponudjac = "owner", Iznos = 1000m, DatumPredaje = DateTime.Now.AddDays(-2) };
            ReflectionHelpers.AddPonudaToManager(ponudaManager, existing);

            var updated = new Ponuda { Id = 10, TenderId = 50, Ponudjac = "owner", Iznos = 1200m, DatumPredaje = DateTime.Now };

            // Act
            ponudaManager.IzmijeniPonudu(updated, "owner");

            // Assert
            var p = ponudaManager.DohvatiSvePonude().First(x => x.Id == 10);
            Assert.Equal(1200m, p.Iznos);
            Assert.True((DateTime.Now - p.DatumPredaje).TotalSeconds < 5); // datum je upravo postavljen
        }

        [Fact(DisplayName = "IzmijeniPonudu_Throws_WhenNotOwner")]
        public void IzmijeniPonudu_Throws_WhenNotOwner()
        {
            // Arrange
            var ponudaManager = new PonudaManager();
            var existing = new Ponuda { Id = 11, TenderId = 51, Ponudjac = "owner", Iznos = 1000m, DatumPredaje = DateTime.Now.AddDays(-2) };
            ReflectionHelpers.AddPonudaToManager(ponudaManager, existing);

            var updated = new Ponuda { Id = 11, TenderId = 51, Ponudjac = "owner", Iznos = 1200m, DatumPredaje = DateTime.Now };

            // Act & Assert
            var ex = Assert.Throws<Exception>(() => ponudaManager.IzmijeniPonudu(updated, "nemamPravo"));
            Assert.Equal("Ne možete izmijeniti tuđu ponudu!", ex.Message);
        }

        [Fact(DisplayName = "ObrisiPonudu_HappyPath_RemovesWhenOwnerOrNoOwnerProvided")]
        public void ObrisiPonudu_HappyPath_RemovesWhenOwnerOrNoOwnerProvided()
        {
            // Arrange
            var ponudaManager = new PonudaManager();
            var p = new Ponuda { Id = 20, TenderId = 55, Ponudjac = "X", Iznos = 200m, DatumPredaje = DateTime.Now };
            ReflectionHelpers.AddPonudaToManager(ponudaManager, p);

            // Act
            ponudaManager.ObrisiPonudu(20, "X");

            // Assert
            Assert.DoesNotContain(ponudaManager.DohvatiSvePonude(), x => x.Id == 20);
        }

        [Fact(DisplayName = "ObrisiPonudu_Throws_WhenNotOwner")]
        public void ObrisiPonudu_Throws_WhenNotOwner()
        {
            // Arrange
            var ponudaManager = new PonudaManager();
            var p = new Ponuda { Id = 21, TenderId = 55, Ponudjac = "Y", Iznos = 200m, DatumPredaje = DateTime.Now };
            ReflectionHelpers.AddPonudaToManager(ponudaManager, p);

            // Act & Assert
            var ex = Assert.Throws<Exception>(() => ponudaManager.ObrisiPonudu(21, "NetkoDrugi"));
            Assert.Equal("Ne možete obrisati tuđu ponudu!", ex.Message);
        }

        // Data-driven test iz InlineData (stereotip: DataDriven / EdgeCase)
        [Theory(DisplayName = "PregledPonudaZaPonudjaca_DataDriven_Inline")]
        [InlineData("FirmaA")]
        [InlineData("firmaa")] // case-insensitive
        public void PregledPonudaZaPonudjaca_DataDriven_Inline(string ponudjac)
        {
            // Arrange
            var ponudaManager = new PonudaManager();
            ReflectionHelpers.AddPonudaToManager(ponudaManager, new Ponuda { Id = 30, TenderId = 100, Ponudjac = "FirmaA", Iznos = 100m, DatumPredaje = DateTime.Now });
            ReflectionHelpers.AddPonudaToManager(ponudaManager, new Ponuda { Id = 31, TenderId = 100, Ponudjac = "FirmaB", Iznos = 200m, DatumPredaje = DateTime.Now });

            // Act
            var result = ponudaManager.PregledPonudaZaPonudjaca(ponudjac);

            // Assert
            Assert.Single(result);
            Assert.Equal("FirmaA", result[0].Ponudjac, ignoreCase: true);
        }

        // Data-driven: MemberData iz JSON (stereotip: DataDriven + External data)
        [Theory(DisplayName = "DodajPonudu_DataDriven_FromJson")]
        [MemberData(nameof(AplikacijaZaTendere_tim3.Tests.Helpers.ExternalDataForPonude.FromJson), MemberType = typeof(AplikacijaZaTendere_tim3.Tests.Helpers.ExternalDataForPonude))]
        public void DodajPonudu_DataDriven_FromJson(Ponuda ponudaFromJson)
        {
            // Arrange
            var pm = new PonudaManager();
            var tm = new TenderManager();
            ReflectionHelpers.AddTenderToManager(tm, new Tender { Id = ponudaFromJson.TenderId, Naziv = "T", ProcijenjenaVrijednost = ponudaFromJson.Iznos + 1000, DatumObjave = DateTime.Now.AddDays(-2), RokPrijave = DateTime.Now.AddDays(2), DatumZavrsetka = DateTime.Now.AddDays(10), Kategorija = "K" });

            // Act
            pm.DodajPonudu(ponudaFromJson, tm);

            // Assert
            Assert.Contains(pm.DohvatiSvePonude(), x => x.Id == ponudaFromJson.Id && x.Ponudjac == ponudaFromJson.Ponudjac);
        }
    }
}
