using Arboles;

namespace WinFormsArbolesBinarios_2026_I
{
    public partial class Form1 : Form
    {
        private Arbol arbol;
        public Form1()
        {
            InitializeComponent();
            arbol = new Arbol(ptbTree);
        }

        private void txtbInsertNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            

            if ( e.KeyChar == (char)Keys.Enter   )
            {
                int valor = int.Parse(txtbInsertNumber.Text);

                arbol.inserta_nodo(arbol.Raiz, null, valor, 0);
            }
            if( e.KeyChar == (char)Keys.P)
            {
                arbol.preorden(arbol.Raiz);
            }
        }
    }
}
