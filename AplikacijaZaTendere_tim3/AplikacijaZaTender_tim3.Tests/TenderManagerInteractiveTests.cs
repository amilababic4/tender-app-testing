using System;
using System.IO;
using System.Linq;
using AplikacijaZaTendere_tim3;
using AplikacijaZaTendere_tim3.Models;
using Xunit;

namespace AplikacijaZaTendere_tim3.Tests
{
    public class TenderManagerInteractiveTests
    {
        [Fact(DisplayName = "PrikaziSveTendere_PrintsMessage_WhenEmpty")]
        public void PrikaziSveTendere_PrintsMessage_WhenEmpty()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            tm.PrikaziSveTendere();
            var output = sw.ToString();

            Assert.Contains("Nema kreiranih tendera", output);
        }

        [Fact(DisplayName = "ObrisiTender_HandlesInvalidIdAndNonExistingTender")]
        public void ObrisiTender_HandlesInvalidIdAndNonExistingTender()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // Case 1: invalid ID
            Console.SetIn(new StringReader("abc\n"));
            tm.ObrisiTender();
            Assert.Contains("Neispravan ID", sw.ToString());

            // Case 2: valid ID but tender not found
            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("5\n"));
            tm.ObrisiTender();
            Assert.Contains("ne postoji", sw.ToString());
        }

        [Fact(DisplayName = "ObrisiTender_RemovesExistingTender")]
        public void ObrisiTender_RemovesExistingTender()
        {
            var tm = new TenderManager();
            var t = new Tender { Id = 1, Naziv = "X", ProcijenjenaVrijednost = 100, Kategorija = "K", DatumObjave = DateTime.Now, RokPrijave = DateTime.Now, DatumZavrsetka = DateTime.Now.AddDays(1) };
            var f = typeof(TenderManager).GetField("tenders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var lista = (System.Collections.Generic.List<Tender>)f.GetValue(tm);
            lista.Add(t);

            var sw = new StringWriter();
            Console.SetOut(sw);
            Console.SetIn(new StringReader("1\n"));

            tm.ObrisiTender();
            Assert.DoesNotContain(lista, x => x.Id == 1);
        }

        [Fact(DisplayName = "IzmijeniTender_HandlesInvalidIdAndNotFound")]
        public void IzmijeniTender_HandlesInvalidIdAndNotFound()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // invalid ID
            Console.SetIn(new StringReader("abc\n"));
            tm.IzmijeniTender();
            Assert.Contains("Neispravan ID", sw.ToString());

            // tender ne postoji
            sw.GetStringBuilder().Clear();
            Console.SetIn(new StringReader("3\n"));
            tm.IzmijeniTender();
            Assert.Contains("Tender ne postoji", sw.ToString());
        }

        [Fact(DisplayName = "IzmijeniTender_UpdatesTender_WhenValidInput")]
        public void IzmijeniTender_UpdatesTender_WhenValidInput()
        {
            var tm = new TenderManager();
            var t = new Tender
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
            var field = typeof(TenderManager).GetField("tenders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var lista = (System.Collections.Generic.List<Tender>)field.GetValue(tm);
            lista.Add(t);

            var sw = new StringWriter();
            Console.SetOut(sw);
            // novi naziv, opis, kategorija i vrijednost
            string input = "1\nNoviNaziv\nNoviOpis\nNovaKat\n200\n";
            Console.SetIn(new StringReader(input));

            tm.IzmijeniTender();

            Assert.Equal("NoviNaziv", t.Naziv);
            Assert.Equal("NovaKat", t.Kategorija);
            Assert.Equal(200, t.ProcijenjenaVrijednost);
        }

        [Fact(DisplayName = "KreirajTender_CreatesTender_WithValidInput")]
        public void KreirajTender_CreatesTender_WithValidInput()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // unos: naziv, opis, kategorija, vrijednost, rok prijave, datum završetka
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            var rok = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            var zavrsetak = DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");

            string input = $"Naziv\nOpis\nKat\n1000\n{rok}\n{zavrsetak}\n";
            Console.SetIn(new StringReader(input));

            tm.KreirajTender();

            var field = typeof(TenderManager).GetField("tenders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var lista = (System.Collections.Generic.List<Tender>)field.GetValue(tm);

            Assert.Single(lista);
            Assert.Equal("Naziv", lista[0].Naziv);
        }

        [Fact(DisplayName = "PrikaziNaprednuPretragu_PrintsMessage_WhenEmptyAndNonEmpty")]
        public void PrikaziNaprednuPretragu_PrintsMessage_WhenEmptyAndNonEmpty()
        {
            var tm = new TenderManager();
            var sw = new StringWriter();
            Console.SetOut(sw);

            // prazna lista
            tm.PrikaziNaprednuPretragu(null);
            Assert.Contains("Nema rezultata", sw.ToString());

            // lista sa tenderom
            sw.GetStringBuilder().Clear();
            var t = new Tender { Id = 1, Naziv = "Test", Kategorija = "K", ProcijenjenaVrijednost = 100, DatumObjave = DateTime.Now.AddDays(-2), RokPrijave = DateTime.Now.AddDays(2), DatumZavrsetka = DateTime.Now.AddDays(3) };
            tm.PrikaziNaprednuPretragu(new System.Collections.Generic.List<Tender> { t });
            Assert.Contains("Test", sw.ToString());
        }
    }
}
