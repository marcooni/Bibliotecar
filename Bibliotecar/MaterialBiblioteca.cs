using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Bibliotecar
{

    public abstract class MaterialBiblioteca
    {
         private string aTitulo;

         private string aAutor;
        public string Titulo
        {
            get { return aTitulo; }
            set { aTitulo = value; }
        }
        public string Autor
        {
            get { return aAutor; }
            set { aAutor = value; }
        }


        public MaterialBiblioteca(string pTitulo, string pAutor)
        {
            Titulo = pTitulo;
            Autor = pAutor;
        }

        public abstract void MostrarInformacion();
    }
}