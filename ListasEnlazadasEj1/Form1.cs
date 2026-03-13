using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListasEnlazadasEj1
{
    public partial class Form1 : Form
    {
        ListaEnlazada miLista = new ListaEnlazada();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void ActualizarTabla()
        {
            dgvDatos.Rows.Clear();
            Nodo actual = miLista.GetCabeza();

            while (actual != null)
            {
                dgvDatos.Rows.Add(actual.Id, actual.Nombre, actual.Descripcion);
                actual = actual.Siguiente; 
            }
        }


        private void btnInsertarInicio_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                miLista.InsertarInicio(id, txtNombre.Text, txtDescripcion.Text);
                ActualizarTabla();
                LimpiarCampos();
            }
            catch { MessageBox.Show("Asegúrese de ingresar un ID válido."); }
        }

        private void btnInsertarFinal_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                miLista.InsertarFinal(id, txtNombre.Text, txtDescripcion.Text);
                ActualizarTabla();
                LimpiarCampos();
            }
            catch { MessageBox.Show("Asegúrese de ingresar un ID válido."); }
        }

        private void btnInsertarMedio_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                miLista.InsertarMedio(id, txtNombre.Text, txtDescripcion.Text);
                ActualizarTabla();
                LimpiarCampos();
            }
            catch { MessageBox.Show("Asegúrese de ingresar un ID válido."); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                if (miLista.Eliminar(id))
                {
                    MessageBox.Show("Registro eliminado.");
                    ActualizarTabla();
                }
                else { MessageBox.Show("ID no encontrado."); }
                LimpiarCampos();
            }
            catch { MessageBox.Show("Ingrese un ID para eliminar."); }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                Nodo encontrado = miLista.Buscar(id);
                if (encontrado != null)
                {
                    MessageBox.Show($"Encontrado:\nNombre: {encontrado.Nombre}\nDescripción: {encontrado.Descripcion}");
                }
                else { MessageBox.Show("ID no encontrado."); }
            }
            catch { MessageBox.Show("Ingrese un ID para buscar."); }
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtId.Focus();
        }
    }
}