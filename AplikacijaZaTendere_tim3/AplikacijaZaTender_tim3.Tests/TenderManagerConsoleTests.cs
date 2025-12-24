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
    public class TenderManagerConsoleTests
    {
        private List<Tender> GetTendersList(TenderManager tm)
        {
            var f = typeof(TenderManager)
                .GetField("tenders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (List<Tender>)f.GetValue(tm);
        }

        [SetUp]
        public void Setup()
        {
            Console.SetOut(new StringWriter());
        }

        [Test]
        public void KreirajTender_HappyPath_CreatesTenderSuccessfully()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            string datumRoka = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            string datumZavrsetka = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");
            string input = $"Naziv\nOpis\nKategorija\n1000\n{datumRoka}\n{datumZavrsetka}\n";
            Console.SetIn(new StringReader(input));

            tm.KreirajTender();

            var list = GetTendersList(tm);
            Assert.That(list.Count, Is.EqualTo(1));
            Assert.That(list[0].Naziv, Is.EqualTo("Naziv"));
            Assert.That(sw.ToString().ToLower(), Does.Contain("uspješno"));
        }

        [Test]
        public void KreirajTender_InvalidVrijednost_RetryUntilValid()
        {
            var tm = new TenderManager();

            string rok = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            string zavrsetak = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");
            string input = $"N\nO\nK\n-1\n0\n500\n{rok}\n{zavrsetak}\n";
            Console.SetIn(new StringReader(input));

            tm.KreirajTender();

            var list = GetTendersList(tm);
            Assert.That(list.Count, Is.EqualTo(1));
            Assert.That(list[0].ProcijenjenaVrijednost, Is.EqualTo(500));
        }

        [Test]
        public void UnesiRokPrijave_InvalidAndValidInput()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            string past = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd");
            string future = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");
            string input = $"abc\n{past}\n{future}\n";
            Console.SetIn(new StringReader(input));

            var m = typeof(TenderManager)
                .GetMethod("UnesiRokPrijave", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var rok = (DateTime)m.Invoke(tm, new object[] { DateTime.Now });

            Assert.That(rok, Is.GreaterThan(DateTime.Now));
            Assert.That(sw.ToString(), Does.Contain("Neispravan format"));
            Assert.That(sw.ToString(), Does.Contain("prošlosti"));
        }

        [Test]
        public void UnesiDatumZavrsetka_InvalidAndValidInput()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            string invalid = "abc";
            string tooEarly = DateTime.Now.ToString("yyyy-MM-dd");
            string valid = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");
            string input = $"{invalid}\n{tooEarly}\n{valid}\n";
            Console.SetIn(new StringReader(input));

            var m = typeof(TenderManager)
                .GetMethod("UnesiDatumZavrsetka", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var rok = (DateTime)m.Invoke(tm, new object[] { DateTime.Now.AddDays(1) });

            Assert.That(rok, Is.GreaterThan(DateTime.Now));
            Assert.That(sw.ToString(), Does.Contain("Neispravan format"));
            Assert.That(sw.ToString(), Does.Contain("POSLIJE"));
        }

        [Test]
        public void PrikaziSveTendere_PrintsNoTendersAndThenList()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.PrikaziSveTendere();
            Assert.That(sw.ToString(), Does.Contain("Nema"));

            var list = GetTendersList(tm);
            list.Add(new Tender
            {
                Id = 1,
                Naziv = "Test",
                Opis = "Opis",
                Kategorija = "K",
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now.AddDays(2),
                DatumZavrsetka = DateTime.Now.AddDays(3),
                ProcijenjenaVrijednost = 500
            });

            sw.GetStringBuilder().Clear();
            tm.PrikaziSveTendere();
            Assert.That(sw.ToString(), Does.Contain("Test"));
        }

        [Test]
        public void ObrisiTender_AllBranches()
        {
            var tm = new TenderManager();
            var list = GetTendersList(tm);
            list.Add(new Tender
            {
                Id = 5,
                Naziv = "ZaBrisanje",
                ProcijenjenaVrijednost = 1000,
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now,
                DatumZavrsetka = DateTime.Now.AddDays(1),
                Kategorija = "K"
            });

            var sw = new StringWriter();
            Console.SetOut(sw);

            Console.SetIn(new StringReader("abc\n"));
            tm.ObrisiTender();
            Assert.That(sw.ToString(), Does.Contain("Neispravan"));

            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("99\n"));
            tm.ObrisiTender();
            Assert.That(sw.ToString(), Does.Contain("ne postoji"));

            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("5\n"));
            tm.ObrisiTender();
            Assert.That(sw.ToString().ToLower(), Does.Contain("obrisan"));
        }

        [Test]
        public void IzmijeniTender_AllBranches()
        {
            var tm = new TenderManager();
            var list = GetTendersList(tm);
            list.Add(new Tender
            {
                Id = 10,
                Naziv = "Stari",
                Opis = "O",
                Kategorija = "A",
                ProcijenjenaVrijednost = 100,
                DatumObjave = DateTime.Now,
                RokPrijave = DateTime.Now,
                DatumZavrsetka = DateTime.Now.AddDays(1)
            });

            var sw = new StringWriter();
            Console.SetOut(sw);

            Console.SetIn(new StringReader("abc\n"));
            tm.IzmijeniTender();
            Assert.That(sw.ToString(), Does.Contain("Neispravan"));

            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("99\n"));
            tm.IzmijeniTender();
            Assert.That(sw.ToString().ToLower(), Does.Contain("ne postoji"));

            sw.GetStringBuilder().Clear();
            string input = "10\nNoviNaziv\nNoviOpis\nNovaKat\n200\n";
            Console.SetIn(new StringReader(input));
            tm.IzmijeniTender();

            Assert.That(list[0].Naziv, Is.EqualTo("NoviNaziv"));
            Assert.That(list[0].ProcijenjenaVrijednost, Is.EqualTo(200));
        }

        [Test]
        public void PrikaziNaprednuPretragu_CoversBothBranches()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.PrikaziNaprednuPretragu(null);
            Assert.That(sw.ToString(), Does.Contain("Nema"));

            sw.GetStringBuilder().Clear();
            var t = new Tender
            {
                Id = 1,
                Naziv = "Naz",
                Kategorija = "Kat",
                DatumObjave = DateTime.Now.AddDays(-5),
                RokPrijave = DateTime.Now.AddDays(2),
                DatumZavrsetka = DateTime.Now.AddDays(3),
                ProcijenjenaVrijednost = 100
            };

            tm.PrikaziNaprednuPretragu(new List<Tender> { t });
            Assert.That(sw.ToString(), Does.Contain("Naz"));
            Assert.That(sw.ToString(), Does.Contain("Otvoren"));
        }
    }
}
