using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace abstraccion
{
    internal class Mono : ArtistaAnimal
    {
        public Mono() : base("Mono", "Omnivoro", "hace acrobacias y malabares", true) { }

        public override void PresentarEspectaculo()
        {
            Console.WriteLine($"{Nombre} presenta su truco: {TrucoEspecial}");
        }

        public override void RecibirSueldo()
        {
            Console.WriteLine($"{Nombre} recibe bananas como pago ");
        }
    }
}
