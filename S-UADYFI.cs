using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace S_UADYFI_new_Last_design
{
    public partial class S_UADYFI : Form
    {
        private BibliotecaMusical db = new BibliotecaMusical();
        private int usuarioActualId;
        private bool modoAdmin;
        public S_UADYFI()
        {
            InitializeComponent();
        }
        public S_UADYFI(int idUsuario, bool modo)
        {
            InitializeComponent();
            usuarioActualId = idUsuario;
            modoAdmin = modo;
        }
    }
}
