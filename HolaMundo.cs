using System.Runtime.InteropServices.ObjectiveC;

namespace Ejercicios_WinForms
{
    public partial class HolaMundo : Form
    {
        public HolaMundo()
        {
            InitializeComponent();
        }

        private void btnHelloWorld_Click(object sender, EventArgs e)
        {
            lbHelloWorld.Text = "“¡Hola, WinForms!”";

            btnHelloWorld.Enabled = false;
        }

        private void lbHelloWorld_Click(object sender, EventArgs e)
        {
            
        }
    }
}
