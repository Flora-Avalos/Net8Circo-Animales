using System;
using System.Collections.Generic;

namespace abstraccion
{
    abstract class ArtistaAnimal
    {
        public string Nombre { get; set; }
        public string TipoAlimentacion { get; set; }
        public string TrucoEspecial { get; set;}
        public bool TieneTrucoEspecial { get; set;}


        public ArtistaAnimal(string nombre, string tipoAlimentacion, string trucoEspecial, bool tieneTruco)
        {
            Nombre = nombre;
            TipoAlimentacion = tipoAlimentacion;
            TrucoEspecial = trucoEspecial;
            TieneTrucoEspecial = tieneTruco;
        }

        public void SaludaAlPublico()
        {
            Console.WriteLine($"{Nombre} Saluda al publico");
        }

        public abstract void PresentarEspectaculo();
        public abstract void RecibirSueldo();


    };

    

    



}
