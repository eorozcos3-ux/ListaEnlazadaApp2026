using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LIstaEnlazadaApp
{
    public partial class Form1 : Form
    {
        ListaEnlazada lista = new ListaEnlazada();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lista.InsertarInicio(txtCarnet.Text, txtNombre.Text, txtCarrera.Text);
            MessageBox.Show("Insertado al inicio");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnInsertarFinal_Click(object sender, EventArgs e)
        {
            lista.InsertarFinal(txtCarnet.Text, txtNombre.Text, txtCarrera.Text);
            MessageBox.Show("Insertado al final");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Nodo encontrado = lista.Buscar(txtCarnet.Text);
            if (encontrado != null) 
            {
                MessageBox.Show("Nombre:" + encontrado.nombre + "\nCarrera: " + encontrado.carrera);
        }
    }

        private void btnEliminar_Click(object sender, EventArgs e)

        {
            lista.Eliminar(txtCarnet.Text);
            MessageBox.Show("Registro eliminado");

        }

        private void btnMedio_Click(object sender, EventArgs e)
        {
            int posicion;

            if (int.TryParse(txtPosicion.Text, out posicion))
            {
                lista.InsertarEnPosicion(
                    txtCarnet.Text,
                    txtNombre.Text,
                    txtCarrera.Text,
                    posicion
                );

                MessageBox.Show("Insertado en la posición");
            }
            else
            {
                MessageBox.Show("Ingrese un número válido en posición");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            Nodo actual = lista.ObtenerCabeza();

            while (actual != null)
            {
                dataGridView1.Rows.Add(
                    actual.carnet,
                    actual.nombre,
                    actual.carrera
                );  
                actual = actual.siguiente;
            }
    }
        
      }
}
