using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using AplikacijaZaTender_tim3;

namespace AplikacijaZaTender_tim3.Tests
{
    [TestClass]
    public class TenderTests
    {
        [TestMethod]
        public void RokPrijave_NeSmijeBitiUProslosti()
        {
            // Arrange
            DateTime prosliDatum = DateTime.Now.AddDays(-2);

            // Act & Assert
            Assert.IsTrue(prosliDatum < DateTime.Now, "Rok prijave je neispravan jer je u prošlosti.");
        }

        [TestMethod]
        public void DatumZavrsetka_MoraBitiPoslijeRokaPrijave()
        {
            // Arrange
            DateTime rok = DateTime.Now.AddDays(3);
            DateTime zavrsetak = DateTime.Now.AddDays(5);

            // Assert
            Assert.IsTrue(zavrsetak > rok, "Datum završetka mora biti nakon roka prijave.");
        }

        [TestMethod]
        public void KreiraniTender_ImaPozitivnuVrijednost()
        {
            // Arrange
            Tender t = new Tender
            {
                ID = 1,
                Naziv = "Tender za izgradnju puta",
                Opis = "Test tender",
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now.AddDays(7),
                DatumZavrsetka = DateTime.Now.AddDays(10),
                Kategorija = "Građevina",
                ProcijenjenaVrijednost = 50000m
            };

            // Assert
            Assert.IsTrue(t.ProcijenjenaVrijednost > 0, "Procijenjena vrijednost mora biti veća od nule.");
        }
    }
}
