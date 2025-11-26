using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace actividad_en_clase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            int opcion;
            bool esNumero = int.TryParse(txtNumero.Text, out opcion);

            if (!esNumero)
            {
                lblResultado.Text = "Ingrese un número válido.";
                return;
            }

            switch (opcion)
            {
                case 1:
                    lblResultado.Text = "Hamburguesa Doble + Papas ($25.000)";
                    break;

                case 2:
                    lblResultado.Text = "Pizza Personal + Gaseosa ($10.000)";
                    break;

                case 3:
                    lblResultado.Text = "Ensalada César + Agua ($12.000)";
                    break;

                case 4:
                    lblResultado.Text = "Nuggets x10 + Jugo ($25.000)";
                    break;

                default:
                    lblResultado.Text = "Combo NO existente. Intente de nuevo";
                    break;
            }
        }
    }
}
