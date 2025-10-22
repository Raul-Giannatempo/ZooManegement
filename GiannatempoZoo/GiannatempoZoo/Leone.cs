using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GiannatempoZoo
{
    class Leone : Animale
    {
        public bool IsMaschio { get; set; }
        public int LunghezzaCriniera { get; set; }

        private double _temperaturaCorporeaC = 38.5;
        private DateTime _ultimaPredazione { get; set; }

        public override double CalcolaCiboDiarioKg()
        {
            return 0;
        }

    }
}
