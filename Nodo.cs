using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace LIstaEnlazadaApp
{
    public class Nodo
    {
        public string carnet;
        public string nombre;
        public string carrera;
        public Nodo siguiente;

        public Nodo (string carnet, string nombre, string carrera)
        {
            this.carnet = carnet;
            this.nombre = nombre;
            this.carrera = carrera;
            this.siguiente = null;
        }
    }
}
