using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace abstraccion
{
    internal class Cocodrilo : ArtistaAnimal
    {
        public Cocodrilo() : base("Cocodrilo", "Carnivoro", "Hace equilibrio sobre una pelota", true) { }

        public override void PresentarEspectaculo()
        {

            Console.WriteLine($"{Nombre} presenta su truco: {TrucoEspecial}");
        }

        public override void RecibirSueldo()
        {
            Console.WriteLine($"{Nombre} recibe un carpincho comp pago T-T");
        }
    }
}
