// See https://aka.ms/new-console-template for more information
using abstraccion;

 
class Program {
   

static void Main(string[] args)
    {
        List<ArtistaAnimal> artistas = new List<ArtistaAnimal>()
    {
        new Elefante(),
        new Tigre(),
        new Cocodrilo(),
        new Leon(),
        new Mono()
    };

       

        foreach (var artista in artistas)
        {
            artista.SaludaAlPublico();
            artista.PresentarEspectaculo();
            artista.RecibirSueldo();

            if (artista.Nombre == "Leon")
                Console.WriteLine("Soy el rey de la selva!");

            if (artista.Nombre == "Cocodrilo")
                Console.WriteLine("Cantemos! Hay un cocodrilo, un orangutan, una picara serpiente...");

            if (artista.TrucoEspecial.Contains("malabares"))
                Console.WriteLine($"{artista.Nombre} Demuestra su increible destresa con los malabares ");


            Console.WriteLine("------------------");
        }

        int carnivoros = 0, herbivoros = 0, omnivoros = 0;
        int conTruco = 0;

        foreach (var artista in artistas)
        {
            if(artista.TipoAlimentacion == "Carnivoro") 
                carnivoros++;
            else if (artista.TipoAlimentacion == "Herbivoro") 
                herbivoros++;
            else if (artista.TipoAlimentacion == "Omnivoro") 
                omnivoros++;

            if(artista.TieneTrucoEspecial) 
                conTruco++;
        }

        Console.WriteLine($@"Tipos de animales del circo:
        Carnivoros: {carnivoros}
        Herbivoros: {herbivoros}
        Omnivoros: {omnivoros}
        Animales con truco especial: {conTruco} 
        ");



        Console.ReadLine();
    }
}
