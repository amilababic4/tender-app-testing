using System;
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
            var field = typeof(TenderManager)
                .GetField("tenders", BindingFlags.Instance | BindingFlags.NonPublic);

            if (field == null)
                throw new InvalidOperationException("Field 'tenders' nije pronađen.");

            var list = field.GetValue(manager) as IList<Tender>;
            if (list == null)
            {
                list = new List<Tender>();
                field.SetValue(manager, list);
            }

            list.Add(tender);
        }

        public static void AddPonudaToManager(PonudaManager manager, Ponuda ponuda)
        {
            var field = typeof(PonudaManager)
                .GetField("ponude", BindingFlags.Instance | BindingFlags.NonPublic);

            if (field == null)
                throw new InvalidOperationException("Field 'ponude' nije pronađen.");

            var list = field.GetValue(manager) as IList<Ponuda>;
            if (list == null)
            {
                list = new List<Ponuda>();
                field.SetValue(manager, list);
            }

            list.Add(ponuda);
        }

        // Učitaj JSON iz testdata.json
        public static IEnumerable<Ponuda> LoadPonudeFromJson(string relativePathToJson)
        {
            var fullPath = Path.Combine(AppContext.BaseDirectory, relativePathToJson);
            var json = File.ReadAllText(fullPath);
            return JsonConvert.DeserializeObject<List<Ponuda>>(json);
        }

        // Učitaj CSV
        public static IEnumerable<Ponuda> LoadPonudeFromCsv(string relativePathToCsv)
        {
            var fullPath = Path.Combine(AppContext.BaseDirectory, relativePathToCsv);
            var lines = File.ReadAllLines(fullPath).Skip(1);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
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
}
