using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
using AplikacijaZaTendere_tim3;
using AplikacijaZaTendere_tim3.Models;

namespace AplikacijaZaTendere_tim3.Tests
{
    public class TenderManagerConsoleTests
    {
        private List<Tender> GetTendersList(TenderManager tm)
        {
            var f = typeof(TenderManager).GetField("tenders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (List<Tender>)f.GetValue(tm);
        }

        [Fact(DisplayName = "KreirajTender_HappyPath_CreatesTenderSuccessfully")]
        public void KreirajTender_HappyPath_CreatesTenderSuccessfully()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // Ulaz: naziv, opis, kategorija, vrijednost, rok prijave, datum završetka
            string datumRoka = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            string datumZavrsetka = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");
            string input = $"Naziv\nOpis\nKategorija\n1000\n{datumRoka}\n{datumZavrsetka}\n";
            Console.SetIn(new StringReader(input));

            tm.KreirajTender();

            var list = GetTendersList(tm);
            Assert.Single(list);
            Assert.Equal("Naziv", list[0].Naziv);
            Assert.Contains("uspješno kreiran", sw.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact(DisplayName = "KreirajTender_InvalidVrijednost_RetryUntilValid")]
        public void KreirajTender_InvalidVrijednost_RetryUntilValid()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // prvo neispravna vrijednost, zatim dobra
            string rok = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            string zavrsetak = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");
            string input = $"N\nO\nK\n-1\n0\n500\n{rok}\n{zavrsetak}\n";
            Console.SetIn(new StringReader(input));

            tm.KreirajTender();

            var list = GetTendersList(tm);
            Assert.Single(list);
            Assert.Equal(500, list[0].ProcijenjenaVrijednost);
        }

        [Fact(DisplayName = "UnesiRokPrijave_InvalidAndValidInput")]
        public void UnesiRokPrijave_InvalidAndValidInput()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // prvo neispravan datum, zatim datum prije objave, pa ispravan
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string past = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd");
            string future = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");
            string input = $"abc\n{past}\n{future}\n";
            Console.SetIn(new StringReader(input));

            var m = typeof(TenderManager).GetMethod("UnesiRokPrijave", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var rok = (DateTime)m.Invoke(tm, new object[] { DateTime.Now });

            Assert.True(rok > DateTime.Now);
            Assert.Contains("Neispravan format", sw.ToString());
            Assert.Contains("u prošlosti", sw.ToString());
        }

        [Fact(DisplayName = "UnesiDatumZavrsetka_InvalidAndValidInput")]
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

            var m = typeof(TenderManager).GetMethod("UnesiDatumZavrsetka", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var rok = (DateTime)m.Invoke(tm, new object[] { DateTime.Now.AddDays(1) });

            Assert.True(rok > DateTime.Now);
            Assert.Contains("Neispravan format", sw.ToString());
            Assert.Contains("POSLIJE roka prijave", sw.ToString());
        }

        [Fact(DisplayName = "PrikaziSveTendere_PrintsNoTendersAndThenList")]
        public void PrikaziSveTendere_PrintsNoTendersAndThenList()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // Prazna lista
            tm.PrikaziSveTendere();
            Assert.Contains("Nema kreiranih", sw.ToString());

            // Dodaj tender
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
            Assert.Contains("Test", sw.ToString());
        }

        [Fact(DisplayName = "ObrisiTender_AllBranches")]
        public void ObrisiTender_AllBranches()
        {
            var tm = new TenderManager();
            var list = GetTendersList(tm);
            list.Add(new Tender { Id = 5, Naziv = "ZaBrisanje", ProcijenjenaVrijednost = 1000, DatumObjave = DateTime.Now, RokPrijave = DateTime.Now, DatumZavrsetka = DateTime.Now.AddDays(1), Kategorija = "K" });

            var sw = new StringWriter();
            Console.SetOut(sw);

            // Invalid ID
            Console.SetIn(new StringReader("abc\n"));
            tm.ObrisiTender();
            Assert.Contains("Neispravan", sw.ToString());

            // Non-existent ID
            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("99\n"));
            tm.ObrisiTender();
            Assert.Contains("ne postoji", sw.ToString());

            // Valid ID (delete)
            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("5\n"));
            tm.ObrisiTender();
            Assert.Contains("uspješno obrisan", sw.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact(DisplayName = "IzmijeniTender_AllBranches")]
        public void IzmijeniTender_AllBranches()
        {
            var tm = new TenderManager();
            var list = GetTendersList(tm);
            list.Add(new Tender { Id = 10, Naziv = "Stari", Opis = "O", Kategorija = "A", ProcijenjenaVrijednost = 100, DatumObjave = DateTime.Now, RokPrijave = DateTime.Now, DatumZavrsetka = DateTime.Now.AddDays(1) });

            var sw = new StringWriter();
            Console.SetOut(sw);

            // Invalid ID
            Console.SetIn(new StringReader("abc\n"));
            tm.IzmijeniTender();
            Assert.Contains("Neispravan", sw.ToString());

            // Tender ne postoji
            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("99\n"));
            tm.IzmijeniTender();
            Assert.Contains("ne postoji", sw.ToString(), StringComparison.OrdinalIgnoreCase);

            // Valid
            sw.GetStringBuilder().Clear();
            string input = "10\nNoviNaziv\nNoviOpis\nNovaKat\n200\n";
            Console.SetIn(new StringReader(input));
            tm.IzmijeniTender();

            Assert.Equal("NoviNaziv", list[0].Naziv);
            Assert.Equal(200, list[0].ProcijenjenaVrijednost);
        }

        [Fact(DisplayName = "PrikaziNaprednuPretragu_CoversBothBranches")]
        public void PrikaziNaprednuPretragu_CoversBothBranches()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // prazna lista
            tm.PrikaziNaprednuPretragu(null);
            Assert.Contains("Nema rezultata", sw.ToString());

            // lista sa tenderom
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
            Assert.Contains("Naz", sw.ToString());
            Assert.Contains("Otvoren", sw.ToString());
        }
    }
}
