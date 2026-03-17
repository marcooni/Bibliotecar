using System;

namespace Bibliotecar
{
    public class Libro : MaterialBiblioteca
    {
       
        private int aCantidadPaginas;

        public int CantidadPaginas
        {
            get { return aCantidadPaginas; }
            set { aCantidadPaginas = value; }
        }

        public Libro(string pTitulo, string pAutor, int pCantidadPaginas)
            : base(pTitulo, pAutor)
        {
            CantidadPaginas = pCantidadPaginas;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== Libro ===");
            Console.WriteLine("Título: " + Titulo);
            Console.WriteLine("Autor: " + Autor);
            Console.WriteLine("Cantidad de páginas: " + CantidadPaginas);
        }
    }
}

