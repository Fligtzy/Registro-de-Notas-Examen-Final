using System;
using System.Windows.Forms;

namespace RegistroNotas
{
    public partial class Form1 : Form
    {
        // Constantes
        const double NOTA_APROBACION = 70;
        const int CANTIDAD_NOTAS = 3;
        const double NOTA_MINIMA = 0;
        const double NOTA_MAXIMA = 100;

        // Contadores y acumuladores (nivel de formulario)
        int estudiantes = 0;
        int aprobados = 0;
        int reprobados = 0;
        double sumaPromedios = 0;
        double promedioMayor = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // Valida una nota con el ErrorProvider: debe ser un número entre 0 y 100
        private bool ValidarNota(TextBox txt)
        {
            double nota;
            if (!double.TryParse(txt.Text, out nota) || nota < NOTA_MINIMA || nota > NOTA_MAXIMA)
            {
                errorProvider1.SetError(txt, "No es un número entre 0 y 100");
                return false;
            }
            errorProvider1.SetError(txt, "");
            return true;
        }

        // Evento Click de "Registrar": valida, muestra promedio y estado,
        // actualiza los contadores y desactiva el botón
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            bool valido = true;

            // Matrícula: no puede estar vacía
            if (txtMatricula.Text.Trim() == "")
            {
                errorProvider1.SetError(txtMatricula, "Está vacío");
                valido = false;
            }
            else
            {
                errorProvider1.SetError(txtMatricula, "");
            }

            // Nombre: no puede estar vacío ni tener números o símbolos
            string nombre = txtNombre.Text.Trim();
            bool nombreCorrecto = nombre != "";
            foreach (char c in nombre)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    nombreCorrecto = false;
                }
            }
            if (!nombreCorrecto)
            {
                errorProvider1.SetError(txtNombre, "Está vacío o contiene números o símbolos");
                valido = false;
            }
            else
            {
                errorProvider1.SetError(txtNombre, "");
            }

            // Notas: número entre 0 y 100
            if (!ValidarNota(txtNota1)) valido = false;
            if (!ValidarNota(txtNota2)) valido = false;
            if (!ValidarNota(txtNota3)) valido = false;

            // Error: hay campos inválidos
            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos. Revise los campos marcados.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Calcular promedio
            double nota1 = double.Parse(txtNota1.Text);
            double nota2 = double.Parse(txtNota2.Text);
            double nota3 = double.Parse(txtNota3.Text);
            double promedio = (nota1 + nota2 + nota3) / CANTIDAD_NOTAS;

            // Estado
            string estado;
            if (promedio >= NOTA_APROBACION)
            {
                estado = "Aprobado";
                aprobados++;
            }
            else
            {
                estado = "Reprobado";
                reprobados++;
            }

            // Actualizar contadores y acumuladores
            estudiantes++;
            sumaPromedios += promedio;
            if (promedio > promedioMayor)
            {
                promedioMayor = promedio;
            }

            // Mostrar resultado y desactivar el botón
            lblResultado.Text = "Promedio: " + promedio.ToString("0.00") + " Estado: " + estado;
            btnRegistrar.Enabled = false;

            // Warning: promedio menor de 70
            if (promedio < NOTA_APROBACION)
            {
                MessageBox.Show("El estudiante tiene un promedio menor de 70.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Evento Click de "Nuevo": limpia los campos y activa Registrar, sin borrar los contadores
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            errorProvider1.Clear();
            lblResultado.Text = "Promedio: -- Estado: --";
            btnRegistrar.Enabled = true;
            txtMatricula.Focus();
        }

        // Evento Click de "Resumen": muestra aprobados, reprobados, promedio del curso y promedio mayor
        private void btnResumen_Click(object sender, EventArgs e)
        {
            // Warning: no hay estudiantes
            if (estudiantes == 0)
            {
                MessageBox.Show("No hay estudiantes registrados.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double promedioCurso = sumaPromedios / estudiantes;
            string resumen = "Aprobados: " + aprobados +
                             " Reprobados: " + reprobados +
                             " Promedio del curso: " + promedioCurso.ToString("0.00") +
                             " Mayor: " + promedioMayor.ToString("0.00");

            lblResumen.Text = resumen;

            // Information: resumen del curso
            MessageBox.Show(resumen, "Resumen del curso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Evento Click de "Salir": pregunta antes de cerrar
        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Question (Sí/No)
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
