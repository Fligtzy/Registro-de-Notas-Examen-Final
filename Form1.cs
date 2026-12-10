using System;
using System.Windows.Forms;

namespace RegistroNotas
{
    public partial class Form1 : Form
    {
       
        const double NOTA_APROBACION = 70;
        const int CANTIDAD_NOTAS = 3;
        const double NOTA_MINIMA = 0;
        const double NOTA_MAXIMA = 100;

      
        int estudiantes = 0;
        int aprobados = 0;
        int reprobados = 0;
        double sumaPromedios = 0;
        double promedioMayor = 0;

        public Form1()
        {
            InitializeComponent();
        }

       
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

        
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            bool valido = true;

           
            if (txtMatricula.Text.Trim() == "")
            {
                errorProvider1.SetError(txtMatricula, "Está vacío");
                valido = false;
            }
            else
            {
                errorProvider1.SetError(txtMatricula, "");
            }

           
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

           
            if (!ValidarNota(txtNota1)) valido = false;
            if (!ValidarNota(txtNota2)) valido = false;
            if (!ValidarNota(txtNota3)) valido = false;

            
            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos. Revise los campos marcados.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            double nota1 = double.Parse(txtNota1.Text);
            double nota2 = double.Parse(txtNota2.Text);
            double nota3 = double.Parse(txtNota3.Text);
            double promedio = (nota1 + nota2 + nota3) / CANTIDAD_NOTAS;

            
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

           
            estudiantes++;
            sumaPromedios += promedio;
            if (promedio > promedioMayor)
            {
                promedioMayor = promedio;
            }

           
            lblResultado.Text = "Promedio: " + promedio.ToString("0.00") + " Estado: " + estado;
            btnRegistrar.Enabled = false;

           
            if (promedio < NOTA_APROBACION)
            {
                MessageBox.Show("El estudiante tiene un promedio menor de 70.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

      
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

        
        private void btnResumen_Click(object sender, EventArgs e)
        {
          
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

           
            MessageBox.Show(resumen, "Resumen del curso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

      
        private void btnSalir_Click(object sender, EventArgs e)
        {
           
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
