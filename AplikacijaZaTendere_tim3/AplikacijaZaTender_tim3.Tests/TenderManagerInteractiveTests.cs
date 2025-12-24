using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using AplikacijaZaTendere_tim3;
using AplikacijaZaTendere_tim3.Models;

namespace AplikacijaZaTendere_tim3.Tests
{
    [TestFixture]
    public class TenderManagerInteractiveTests
    {
        [SetUp]
        public void Setup()
        {
            Console.SetOut(new StringWriter());
        }

        [Test]
        public void PrikaziSveTendere_PrintsMessage_WhenEmpty()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.PrikaziSveTendere();

            Assert.That(sw.ToString(), Does.Contain("Nema kreiranih tendera"));
        }

        [Test]
        public void ObrisiTender_HandlesInvalidIdAndNonExistingTender()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // Case 1: invalid ID
            Console.SetIn(new StringReader("abc\n"));
            tm.ObrisiTender();
            Assert.That(sw.ToString(), Does.Contain("Neispravan ID"));

            // Case 2: valid ID but tender not found
            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("5\n"));
            tm.ObrisiTender();
            Assert.That(sw.ToString(), Does.Contain("ne postoji"));
        }

        [Test]
        public void ObrisiTender_RemovesExistingTender()
        {
            var tm = new TenderManager();

            var tender = new Tender
            {
                Id = 1,
                Naziv = "X",
                ProcijenjenaVrijednost = 100,
                Kategorija = "K",
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now,
                DatumZavrsetka = DateTime.Now.AddDays(1)
            };

            var field = typeof(TenderManager)
                .GetField("tenders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var lista = (List<Tender>)field.GetValue(tm);
            lista.Add(tender);

            Console.SetIn(new StringReader("1\n"));
            tm.ObrisiTender();

            Assert.That(lista.Any(x => x.Id == 1), Is.False);
        }

        [Test]
        public void IzmijeniTender_HandlesInvalidIdAndNotFound()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // invalid ID
            Console.SetIn(new StringReader("abc\n"));
            tm.IzmijeniTender();
            Assert.That(sw.ToString(), Does.Contain("Neispravan ID"));

            // tender ne postoji
            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("3\n"));
            tm.IzmijeniTender();
            Assert.That(sw.ToString(), Does.Contain("Tender ne postoji"));
        }

        [Test]
        public void IzmijeniTender_UpdatesTender_WhenValidInput()
        {
            var tm = new TenderManager();

            var tender = new Tender
            {
                Id = 1,
                Naziv = "Stari",
                Opis = "Opis",
                Kategorija = "A",
                ProcijenjenaVrijednost = 100,
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now.AddDays(2),
                DatumZavrsetka = DateTime.Now.AddDays(3)
            };

            var field = typeof(TenderManager)
                .GetField("tenders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var lista = (List<Tender>)field.GetValue(tm);
            lista.Add(tender);

            string input = "1\nNoviNaziv\nNoviOpis\nNovaKat\n200\n";
            Console.SetIn(new StringReader(input));

            tm.IzmijeniTender();

            Assert.That(tender.Naziv, Is.EqualTo("NoviNaziv"));
            Assert.That(tender.Kategorija, Is.EqualTo("NovaKat"));
            Assert.That(tender.ProcijenjenaVrijednost, Is.EqualTo(200));
        }

        [Test]
        public void KreirajTender_CreatesTender_WithValidInput()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            var rok = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            var zavrsetak = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");

            string input = $"Naziv\nOpis\nKat\n1000\n{rok}\n{zavrsetak}\n";
            Console.SetIn(new StringReader(input));

            tm.KreirajTender();

            var field = typeof(TenderManager)
                .GetField("tenders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var lista = (List<Tender>)field.GetValue(tm);

            Assert.That(lista.Count, Is.EqualTo(1));
            Assert.That(lista[0].Naziv, Is.EqualTo("Naziv"));
        }

        [Test]
        public void PrikaziNaprednuPretragu_PrintsMessage_WhenEmptyAndNonEmpty()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // prazna lista
            tm.PrikaziNaprednuPretragu(null);
            Assert.That(sw.ToString(), Does.Contain("Nema rezultata"));

            // lista sa tenderom
            sw.GetStringBuilder().Clear();

            var tender = new Tender
            {
                Id = 1,
                Naziv = "Test",
                Kategorija = "K",
                ProcijenjenaVrijednost = 100,
                DatumObjave = DateTime.Now.AddDays(-2),
                RokPrijave = DateTime.Now.AddDays(2),
                DatumZavrsetka = DateTime.Now.AddDays(3)
            };

            tm.PrikaziNaprednuPretragu(new List<Tender> { tender });
            Assert.That(sw.ToString(), Does.Contain("Test"));
        }
    }
}
