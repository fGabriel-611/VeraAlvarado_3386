using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VA_Clases
{   
    public class Vertice
    {
        public string nombre;
        public Arista lista_aristas = null;
        public Vertice sig = null;
        public void insertarArista(Vertice fin, int precio)
        {
            Arista nuevo = new Arista();
            nuevo.fin = fin;
            nuevo.precio = precio;
            if (lista_aristas == null)
            {
                lista_aristas = nuevo;
            }
            else
            {
                Arista temp = lista_aristas;
                while (temp.sig != null)
                    temp = temp.sig;
                temp.sig = nuevo;
            }
        }
    }
}
