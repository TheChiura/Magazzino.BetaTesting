using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MagazzinoCode.Pages
{
    public partial class FormQ : Form
    {
        #region Variabili

        readonly string Descrizione;

        #endregion Variabili
        public FormQ(string descrizione)
        {
            InitializeComponent();
            lblTxT.Text = descrizione;
            Descrizione = descrizione;

            // POSIZIONE DEL Button 'OK'
            btnOK.Location = new Point((Size.Width / 2) - btnOK.Width / 2, btnOK.Location.Y);
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            if (Descrizione.StartsWith("Numero"))
                tBinput.MaxLength = 7;
            else
                tBinput.MaxLength = 70;
        }
    }
}
