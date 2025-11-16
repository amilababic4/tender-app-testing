using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AplikacijaZaTendere_tim3.Models;
using System.Threading.Tasks;

namespace AplikacijaZaTendere_tim3.Managers
{
    public class PonudaManager
    {
        private List<Ponuda> ponude = new List<Ponuda>();

        // DODAVANJE PONUDE 
        public void DodajPonudu(Ponuda ponuda, TenderManager tenderManager)
        {
            //dodano za tdd 
            var tender = tenderManager.NadjiTenderPoId(ponuda.TenderId);

            if (tender.Status == "Zatvoren")
                throw new Exception("Tender je zatvoren – prijave nisu moguće");

            if (ponuda.DatumPredaje > tender.RokPrijave)
                throw new Exception("Ponuda predana nakon isteka roka");

            //kraj

            if (!tenderManager.PostojiTender(ponuda.TenderId))
                throw new Exception("Tender ne postoji");

            if (ponuda.Iznos <= 0)
                throw new Exception("Iznos mora biti pozitivan");

            ponude.Add(ponuda);
        }

        //  IZMJENA PONUDE 
        public void IzmijeniPonudu(Ponuda ponuda, string trenutniPonudjac)
        {
            var p = ponude.FirstOrDefault(x => x.Id == ponuda.Id);
            if (p == null)
                throw new Exception("Ponuda ne postoji");

            //  Ograničenje: samo vlasnik ponude može izmijeniti svoju ponudu
            if (!string.Equals(p.Ponudjac, trenutniPonudjac, StringComparison.OrdinalIgnoreCase))
                throw new Exception("Ne možete izmijeniti tuđu ponudu!");

            // Ažuriranje samo ako je ponuđač isti
            p.Iznos = ponuda.Iznos;
            p.DatumPredaje = DateTime.Now;
        }

        //  BRISANJE PONUDE 
        public void ObrisiPonudu(int id, string trenutniPonudjac = null)
        {
            var p = ponude.FirstOrDefault(x => x.Id == id);
            if (p == null)
                throw new Exception("Ponuda ne postoji");

            // Ako je zadat trenutni ponuđač, provjera vlasništva
            if (trenutniPonudjac != null &&
                !string.Equals(p.Ponudjac, trenutniPonudjac, StringComparison.OrdinalIgnoreCase))
                throw new Exception("Ne možete obrisati tuđu ponudu!");

            ponude.Remove(p);
        }

        // PREGLED PONUDA ZA TENDER 
        public List<Ponuda> PregledPonudaZaTender(int tenderId)
        {
            return ponude.Where(p => p.TenderId == tenderId).ToList();
        }

        //  DOHVATI SVE PONUDE 
        public List<Ponuda> DohvatiSvePonude()
        {
            return ponude;
        }

        // PREGLED PONUDA ZA PONUĐAČA 
        public List<Ponuda> PregledPonudaZaPonudjaca(string ponudjac)
        {
            return ponude.Where(p =>
                p.Ponudjac.Equals(ponudjac, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
