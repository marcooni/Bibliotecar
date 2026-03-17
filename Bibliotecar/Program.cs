using Bibliotecar;
using System;
using System.Collections.Generic;

namespace Bibliotecar
{
    class Program
    {
        static void Main(string[] args)
        {
            List<MaterialBiblioteca> materiales = new List<MaterialBiblioteca>();

            materiales.Add(new Libro("Cien años de soledad", "Gabriel García Márquez", 417));
            materiales.Add(new Libro("La Luna llena", "Oscar Ruiz", 234));
            materiales.Add(new Libro("Cien años de Compañia", "Gabriel Raul Nuñez", 542));


            materiales.Add(new DVD("Interestelar", "Christopher Nolan", 169));
            materiales.Add(new DVD("Chuky", "James Lan", 200));
            materiales.Add(new DVD("Maléfica", "Joshua King", 180));

            foreach (MaterialBiblioteca material in materiales)
            {
                material.MostrarInformacion();
                Console.WriteLine();
            }
        }
    }
}