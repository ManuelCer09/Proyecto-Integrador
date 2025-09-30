using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_genérico_de_gestión_de_datos_estudiantiles
{
    public partial class Form1 : Form
    {
        private Repositorio<Estudiante> repo;
        public Form1()
        {
            InitializeComponent();
            repo = new Repositorio<Estudiante>(10); // capacidad mínima 10 (ajusta si quieres)
            ActualizarGrid();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text.Trim(), out int id))
            {
                MessageBox.Show("Id inválido. Debe ser un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Nombre no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtEdad.Text.Trim(), out int edad))
            {
                MessageBox.Show("Edad inválida. Debe ser un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(txtCalif.Text.Trim(), out double calif))
            {
                MessageBox.Show("Calificación inválida. Debe ser número (ej. 85.5).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (edad < 0 || edad > 120)
            {
                MessageBox.Show("Edad fuera de rango.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (calif < 0 || calif > 100)
            {
                MessageBox.Show("Calificación debe estar entre 0 y 100.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Validar unicidad Id
            var existentes = repo.Listar();
            if (existentes.Any(x => x.Id == id))
            {
                MessageBox.Show("Ya existe un estudiante con ese Id. Usa otro Id.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Estudiante nuevo = new Estudiante
            {
                Id = id,
                Nombre = nombre,
                Edad = edad,
                Calificacion = calif
            };
            bool agregado = repo.Agregar(nuevo);
            if (!agregado)
            {
                MessageBox.Show($"Repositorio lleno (capacidad {repo.Capacidad}). No se puede agregar más.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LimpiarCamposEntrada();
            ActualizarGrid();
            MessageBox.Show("Estudiante agregado correctamente.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            ActualizarGrid();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBuscarId.Text.Trim(), out int idBuscado))
            {
                MessageBox.Show("Id inválido para buscar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Estudiante[] arreglo = repo.ObtenerArreglo(); // incluye posiciones vacías (default/null)
            Estudiante encontrado = BuscarRecursivo(arreglo, idBuscado, 0);
            if (encontrado == null)
            {
                MessageBox.Show("No se encontró estudiante con Id = " + idBuscado, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Estudiante encontrado:\n" +
                                $"Id: {encontrado.Id}\nNombre: {encontrado.Nombre}\nEdad: {encontrado.Edad}\nCalificación: {encontrado.Calificacion}",
                                "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private Estudiante BuscarRecursivo(Estudiante[] arr, int id, int indice)
        {
            if (arr == null) return null;
            if (indice >= arr.Length) return null;
            var item = arr[indice];
            if (item != null && item.Id == id) return item;
            return BuscarRecursivo(arr, id, indice + 1);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEliminarIndice.Text.Trim(), out int indice))
            {
                MessageBox.Show("Índice inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool eliminado = repo.EliminarPorIndice(indice);
            if (!eliminado)
            {
                MessageBox.Show("No se pudo eliminar. Índice inválido o posición ya vacía.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ActualizarGrid();
            MessageBox.Show($"Elemento en índice {indice} eliminado.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            var lista = repo.Listar();
            if (lista.Length == 0)
            {
                lblPromedio.Text = "Promedio: N/A (sin estudiantes)";
                return;
            }

            double suma = 0.0;
            foreach (var s in lista)
            {
                suma += s.Calificacion;
            }
            double promedio = suma / lista.Length;
            lblPromedio.Text = $"Promedio: {promedio:F2} (basado en {lista.Length} estudiantes)";
        }
        private void ActualizarGrid()
        {
            var arrCompleto = repo.ObtenerArreglo();
            var tabla = new System.Data.DataTable();
            tabla.Columns.Add("Índice", typeof(int));
            tabla.Columns.Add("Id", typeof(int));
            tabla.Columns.Add("Nombre", typeof(string));
            tabla.Columns.Add("Edad", typeof(int));
            tabla.Columns.Add("Calificación", typeof(double));

            for (int i = 0; i < arrCompleto.Length; i++)
            {
                var s = arrCompleto[i];
                if (s == null)
                {
                    tabla.Rows.Add(i, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value);
                }
                else
                {
                    tabla.Rows.Add(i, s.Id, s.Nombre, s.Edad, s.Calificacion);
                }
            }

            dgvEstudiantes.DataSource = tabla;
        }
        private void LimpiarCamposEntrada()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtEdad.Text = "";
            txtCalif.Text = "";
        }
    }
}
