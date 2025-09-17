using System;
using System.Collections.Generic;
using System.Linq;


namespace abstraccion
{
     class Tigre : ArtistaAnimal
    {
        public Tigre() : base("Tigre", "Carnivoro", "Salta aros de fuego", true) { }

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
