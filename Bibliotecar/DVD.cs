using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bibliotecar
{
    public class DVD : MaterialBiblioteca
    {
        private int aDuracion;
        public int Duracion
        {
            get { return aDuracion; }
            set { aDuracion = value; }
        }


        public DVD(string pTitulo, string pAutor, int pDuracion)
            : base(pTitulo, pAutor)
        {
            Duracion = pDuracion;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== DVD ===");
            Console.WriteLine("Título: " + Titulo);
            Console.WriteLine("Autor: " + Autor);
            Console.WriteLine("Duración: " + Duracion + " minutos");
        }
    }
}