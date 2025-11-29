using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bus_Estructura
{
    public partial class Form1: Form
    {
        private EstacionDeAutobus estacion;
        public Form1()
        {
            InitializeComponent();
            estacion = new EstacionDeAutobus();
            ActualizarVisualizacion();
        }

        private void btnAgregarPrioritario_Click(object sender, EventArgs e)
        {
            string id = txtIDPasajero.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Ingrese un ID/Nombre para el pasajero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Llamada a la lógica de la Estación (PUSH a la Pila)
            estacion.LlegadaPasajero(id, true);
            txtIDPasajero.Clear();
            ActualizarVisualizacion();
        }

        private void btnAgregarRegular_Click(object sender, EventArgs e)
        {
            string id = txtIDPasajero.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Ingrese un ID/Nombre para el pasajero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Llamada a la lógica de la Estación (ENQUEUE a la Cola)
            estacion.LlegadaPasajero(id, false);
            txtIDPasajero.Clear();
            ActualizarVisualizacion();
        }

        private void btnLlamarSiguiente_Click(object sender, EventArgs e)
        {
            Pasajero p = estacion.SubirAlAutobusYDevolverPasajero();

            if (p != null)
            {
                // Muestra el pasajero que fue llamado (lógica de prioridad aplicada)
                string tipo = p.EsPrioritario ? "Prioritario (POP)" : "Regular (DEQUEUE)";
                lblMensajeSistema.Text = $"📢 ¡Pasajero {p.Nombre} aborda! ({tipo})";
            }
            else
            {
                lblMensajeSistema.Text = "🛑 No quedan pasajeros esperando. Esperando nuevo autobús.";
            }

            ActualizarVisualizacion();
        }

        private void ActualizarVisualizacion()
        {
            // Suponemos que tienes métodos públicos GetContenido() en Pila y Cola
            // que devuelven el ArrayList o una lista de Pasajeros actualizados.

            // --- Pila Prioritaria (LIFO) ---
            lstPilaPrioridad.Items.Clear();

            // Obtener el contenido. La Pila debe mostrarse LIFO (último arriba).
            // Si GetContenido devuelve el ArrayList interno, debemos recorrerlo al revés:

            // Simulación de recorrido inverso para mostrar LIFO:
            var contenidoPila = estacion.FilaPrioritaria.GetContenido(); // Asume que agregaste esta propiedad/método
            for (int i = contenidoPila.Count - 1; i >= 0; i--)
            {
                Pasajero p = (Pasajero)contenidoPila[i];
                lstPilaPrioridad.Items.Add(p.Nombre); // Muestra solo el nombre
            }

            // --- Cola Regular (FIFO) ---
            lstColaRegular.Items.Clear();
            var contenidoCola = estacion.FilaRegular.GetContenido(); // Asume que agregaste esta propiedad/método

            // Recorrido normal para mostrar FIFO (primero arriba):
            foreach (Pasajero p in contenidoCola)
            {
                lstColaRegular.Items.Add(p.Nombre);
            }
        }
    }
}
