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
            return Peso / 20;
        }
        public virtual double CalcolaCostoGestioneMensile()
        {
            return 100;
        }
        public virtual string EmettiVerso()
        {
            return "l'animale emette un verso";
        }
        public void AggiornaPeso(int NuovoPeso)
        {
            if (Peso >= 0)
            {
                Peso = NuovoPeso;
                CalcolaVariazionePesoPercentuale();
                DetermnaStatoSaluteAutomatico();
            }
            else
            {
                Console.WriteLine("il peso non può essere negativo");
            }
        }
        public void EffettuaControlloVeterinario()
        {
            _NumeroControlliVeterinari++;
        }
        public virtual string MostraInformazioni()
        {
            return $"\nNome: {Nome}, " +
                   $"\nSpecie: {Specie}, " +
                   $"\nEtà: {Eta}, " +
                   $"\nPeso: {Peso}, " +
                   $"\nStato di Salute: {StatoDiSalute}, " +
                   $"\nControlli Veterinari: {_NumeroControlliVeterinari}";
        }
        private void CalcolaVariazionePesoPercentuale()
        {
            if (_PesoIniziale > 0)
            {
                double variazione = ((Peso - _PesoIniziale) / _PesoIniziale) * 100;
                Console.WriteLine($"Variazione peso: {variazione}%");
            }
        }
        private void DetermnaStatoSaluteAutomatico()
        {
            if (_NumeroControlliVeterinari > 3 && Peso > 0.9 * _PesoIniziale)
            {
                StatoDiSalute = "Ottimo";
            }
            else if (_NumeroControlliVeterinari > 2)
            {
                StatoDiSalute = "Buono";
            }
            else if (_NumeroControlliVeterinari > 1)
            {
                StatoDiSalute = "Discreto";
            }
            else
            {
                StatoDiSalute = "Critico";
            }
        }
    }
}
