using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiPet
{
    class Mascota
    {
        private string _nombre;

        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public virtual void HacerSonido()
        {
            Console.WriteLine("La mascota hace un sonido.");
        }
    }

    class Perro : Mascota
    {
        public override void HacerSonido()
        {
            Console.WriteLine("Guau guau");
        }
    }

    class Gato : Mascota
    {
        public override void HacerSonido()
        {
            Console.WriteLine("Miau miau");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Mascota> mascotas = new List<Mascota>();

            mascotas.Add(new Perro { Nombre = "Firulais" });
            mascotas.Add(new Gato { Nombre = "Michi" });

            foreach (Mascota mascota in mascotas)
            {
                Console.WriteLine("Nombre: " + mascota.Nombre);
                mascota.HacerSonido();
            }

            Console.ReadKey();
        }
    }

}