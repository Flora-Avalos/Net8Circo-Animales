using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace abstraccion
{
     class Elefante : ArtistaAnimal
    {
        public Elefante() : base ("Elefante", "Herbivoro", "Hace malabares",true) { }

        public override void PresentarEspectaculo()
        {
            Console.WriteLine($"{Nombre} presenta su truco: {TrucoEspecial}");
        }

        public override void RecibirSueldo()
        {
            Console.WriteLine($"{Nombre} recibe una bolsa de mani como pago");
        }






    }
}
