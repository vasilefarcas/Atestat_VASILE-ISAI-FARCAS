using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LICENTA_VASILE_ISAI_FARCAS
{
    public partial class Date_Licenta : Form
    {
        public Date_Licenta()
        {
            InitializeComponent();
            ThemeManager.Apply(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
