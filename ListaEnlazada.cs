using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LIstaEnlazadaApp
{
    public class ListaEnlazada
        {
            Nodo cabeza;

            public ListaEnlazada()
            {
                cabeza = null;
            }

            // Insertar al inicio
            public void InsertarInicio(string carnet, string nombre, string carrera)
            {
                Nodo nuevo = new Nodo(carnet, nombre, carrera);
                nuevo.siguiente = cabeza;
                cabeza = nuevo;
            }

            // Insertar al final
            public void InsertarFinal(string carnet, string nombre, string carrera)
            {
                Nodo nuevo = new Nodo(carnet, nombre, carrera);

                if (cabeza == null)
                {
                    cabeza = nuevo;
                    return;
                }

                Nodo actual = cabeza;

                while (actual.siguiente != null)
                {
                    actual = actual.siguiente;
                }

                actual.siguiente = nuevo;
            }

            // Buscar
            public Nodo Buscar(string carnet)
            {
                Nodo actual = cabeza;

                while (actual != null)
                {
                    if (actual.carnet == carnet)
                    {
                        return actual;
                    }

                    actual = actual.siguiente;
                }

                return null;
            }

            // Eliminar
            public void Eliminar(string carnet)
            {
                if (cabeza == null)
                    return;

                if (cabeza.carnet == carnet)
                {
                    cabeza = cabeza.siguiente;
                    return;
                }

                Nodo actual = cabeza;

                while (actual.siguiente != null)
                {
                    if (actual.siguiente.carnet == carnet)
                    {
                        actual.siguiente = actual.siguiente.siguiente;
                        return;
                    }

                    actual = actual.siguiente;
                }
        }

        // Insertar en una posición específica
        public void InsertarEnPosicion(string carnet, string nombre, string carrera, int posicion)
        {
            Nodo nuevo = new Nodo(carnet, nombre, carrera);

            if (posicion == 0)
            {
                nuevo.siguiente = cabeza;
                cabeza = nuevo;
                return;
            }

            Nodo actual = cabeza;
            int contador = 0;

            while (actual != null && contador < posicion - 1)
            {
                actual = actual.siguiente;
                contador++;
            }

            if (actual != null)
            {
                nuevo.siguiente = actual.siguiente;
                actual.siguiente = nuevo;
            }
        }
        public Nodo ObtenerCabeza()
            {
                return cabeza;
        }

    }

        }
    
