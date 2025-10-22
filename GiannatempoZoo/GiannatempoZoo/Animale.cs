using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiannatempoZoo
{
    class Animale
    {
        public string Nome { get; set; }
        public string Specie { get; set; }
        public int Eta { get; set; }
        public int Peso { get; set; }
        public string StatoDiSalute { get; set; }
        public DateOnly DataArrivo { get; set; }
        public int AnniAlloZoo { get; set; }

        private double _PesoIniziale;
        private int _NumeroControlliVeterinari; 

        public virtual double CalcolaCiboDiarioKg()
        {
            return 0;
        }
        public virtual double CalcolaCostoGestioneMensile()
        {
            return 0;
        }
        public virtual string EmettiVerso()
        {
            return "";
        }
        public void AggiornaPeso(double NuovoPeso)
        {
            
        }
        public void EffettuaControlloVeterinario()
        {
            _NumeroControlliVeterinari++;
        }
        public virtual string MostraInformazioni()
        {
            return "";
        }
        private void CalcolaVariazionePesoPercentuale()
        {

        }
        private void DetermnaStatoSaluteAutomatico()
        {

        }
    }
}
