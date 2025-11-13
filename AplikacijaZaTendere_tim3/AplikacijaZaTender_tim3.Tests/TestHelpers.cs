using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using AplikacijaZaTendere_tim3;
using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using Newtonsoft.Json;

namespace AplikacijaZaTendere_tim3.Tests.Helpers
{
    // Pomoćne metode za dodavanje testnih entiteta u privatne liste (refleksija).
    public static class ReflectionHelpers
    {
        public static void AddTenderToManager(TenderManager manager, Tender tender)
        {
            var field = typeof(TenderManager).GetField("tenders", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null) throw new InvalidOperationException("Field 'tenders' nije pronađen.");
            var list = field.GetValue(manager) as IList<Tender>;
            if (list == null)
            {
                // Ako je null, inicijaliziraj novu listu i postavi
                list = new List<Tender>();
                field.SetValue(manager, list);
            }
            list.Add(tender);
        }

        public static void AddPonudaToManager(PonudaManager manager, Ponuda ponuda)
        {
            var field = typeof(PonudaManager).GetField("ponude", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null) throw new InvalidOperationException("Field 'ponude' nije pronađen.");
            var list = field.GetValue(manager) as IList<Ponuda>;
            if (list == null)
            {
                list = new List<Ponuda>();
                field.SetValue(manager, list);
            }
            list.Add(ponuda);
        }

        // Učitaj JSON iz testdata.json u radnom direktoriju
        public static IEnumerable<Ponuda> LoadPonudeFromJson(string relativePathToJson)
        {
            var full = Path.Combine(AppContext.BaseDirectory, relativePathToJson);
            var json = File.ReadAllText(full);
            return JsonConvert.DeserializeObject<List<Ponuda>>(json);
        }

        // Učitaj CSV (jednostavno)
        public static IEnumerable<Ponuda> LoadPonudeFromCsv(string relativePathToCsv)
        {
            var full = Path.Combine(AppContext.BaseDirectory, relativePathToCsv);
            var lines = File.ReadAllLines(full).Skip(1);
            foreach (var l in lines)
            {
                var parts = l.Split(',');
                yield return new Ponuda
                {
                    Id = int.Parse(parts[0]),
                    TenderId = int.Parse(parts[1]),
                    Ponudjac = parts[2],
                    Iznos = decimal.Parse(parts[3]),
                    DatumPredaje = DateTime.Parse(parts[4])
                };
            }
        }
    }

    // MemberData izvori (JSON i CSV)
    public class ExternalDataForPonude
    {
        public static IEnumerable<object[]> FromJson()
        {
            var ponude = ReflectionHelpers.LoadPonudeFromJson("TestData/testdata.json");
            foreach (var p in ponude)
                yield return new object[] { p };
        }

        public static IEnumerable<object[]> FromCsv()
        {
            var ponude = ReflectionHelpers.LoadPonudeFromCsv("TestData/testdata.csv");
            foreach (var p in ponude)
                yield return new object[] { p };
        }
    }
}
