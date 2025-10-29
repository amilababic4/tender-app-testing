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

            public void DodajPonudu(Ponuda ponuda, TenderManager tenderManager)
            {
                if (!tenderManager.PostojiTender(ponuda.TenderId))
                    throw new Exception("Tender ne postoji");
                if (ponuda.Iznos <= 0)
                    throw new Exception("Iznos mora biti pozitivan");
                ponude.Add(ponuda);
            }

            public void IzmijeniPonudu(Ponuda ponuda)
            {
                var p = ponude.FirstOrDefault(x => x.Id == ponuda.Id);
                if (p == null) throw new Exception("Ponuda ne postoji");
                p.Ponudjac = ponuda.Ponudjac;
                p.Iznos = ponuda.Iznos;
                p.DatumPredaje = ponuda.DatumPredaje;
            }

            public void ObrisiPonudu(int id)
            {
                var p = ponude.FirstOrDefault(x => x.Id == id);
                if (p != null) ponude.Remove(p);
            }

            public List<Ponuda> PregledPonudaZaTender(int tenderId)
            {
                return ponude.Where(p => p.TenderId == tenderId).ToList();
            }
        }
    }