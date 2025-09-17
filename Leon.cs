using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstraccion
{
    internal class Leon : ArtistaAnimal
    {
        public Leon() : base("Leon", "Carnivoro", "Rugidos impresionantes y saltos majestuosos", true) { }

        public override void PresentarEspectaculo()
        {
            Console.WriteLine($"{Nombre} presenta su truco: {TrucoEspecial}");
        }

        public override void RecibirSueldo()
        {
            Console.WriteLine($"{Nombre} recibe una gacela como pago");
        }
    }
}
