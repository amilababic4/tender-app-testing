using AplikacijaZaTendere_tim3.Managers;
using AplikacijaZaTendere_tim3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplikacijaZaTendere_tim3.Services
{
        public class IzvjestajService
        {
            private TenderManager tenderManager;

            public IzvjestajService(TenderManager tenderManager)
            {
                this.tenderManager = tenderManager;
            }

        public string GenerisiDetaljanIzvjestaj(Tender tender)
        {
            if (tender == null)
                throw new ArgumentNullException(nameof(tender));

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("╔══════════════════════════════════════════════════════════════╗");
            sb.AppendLine("║           DETALJAN IZVJEŠTAJ O TENDERU                      ║");
            sb.AppendLine("╚══════════════════════════════════════════════════════════════╝");
            sb.AppendLine();

            sb.AppendLine($"ID tendera: {tender.Id}");
            sb.AppendLine($"Naziv: {tender.Naziv}");
            sb.AppendLine($"Opis: {tender.Opis}");
            sb.AppendLine($"Kategorija: {tender.Kategorija}");
            sb.AppendLine($"Procijenjena vrijednost: {tender.ProcijenjenaVrijednost:C}");
            sb.AppendLine($"Datum objave: {tender.DatumObjave:dd.MM.yyyy}");
            sb.AppendLine($"Rok za prijavu: {tender.RokPrijave:dd.MM.yyyy}");
            sb.AppendLine($"Datum završetka: {tender.DatumZavrsetka:dd.MM.yyyy}");
            sb.AppendLine();

            // =========================
            // GRANANJA – STATUS
            // =========================
            if (tender.Status == "Otvoren")
            {
                if (tender.RokPrijave >= DateTime.Now)
                    sb.AppendLine("Status: Otvoren ⏳ (prijave u toku)");
                else
                    sb.AppendLine("Status: Otvoren ⚠ (rok istekao, ali nije zatvoren)");
            }
            else if (tender.Status == "Zatvoren")
            {
                sb.AppendLine("Status: Zatvoren 🔒");
            }
            else
            {
                sb.AppendLine($"Status: {tender.Status}");
            }

            sb.AppendLine();

            // =========================
            // GRANANJA – VRIJEDNOST
            // =========================
            sb.AppendLine("ANALIZA VRIJEDNOSTI:");

            if (tender.ProcijenjenaVrijednost < 10000)
            {
                sb.AppendLine(" - Vrijednost tendera: NISKA 💰");
            }
            else if (tender.ProcijenjenaVrijednost < 50000)
            {
                sb.AppendLine(" - Vrijednost tendera: SREDNJA 💰💰");
            }
            else
            {
                sb.AppendLine(" - Vrijednost tendera: VISOKA 💰💰💰");
            }

            sb.AppendLine();

            // =========================
            // GRANANJA – VREMENSKA ANALIZA
            // =========================
            int danaTrajanja = (tender.RokPrijave - tender.DatumObjave).Days;

            sb.AppendLine("VREMENSKA ANALIZA:");

            if (danaTrajanja < 7)
            {
                sb.AppendLine($" - Kratak rok prijave ({danaTrajanja} dana)");
            }
            else if (danaTrajanja <= 30)
            {
                sb.AppendLine($" - Standardan rok prijave ({danaTrajanja} dana)");
            }
            else
            {
                sb.AppendLine($" - Dug rok prijave ({danaTrajanja} dana)");
            }

            sb.AppendLine();
            sb.AppendLine("══════════════════════════════════════════════════════════════");

            return sb.ToString();
        }
    }
    }