using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software_DieAttach
{
    public static class Input
    {
        public static string MostraDialog(string testo, string descrizione, Form owner)
        {
            Form finestra = new Form()
            {
                Width = 450,
                Height = 220,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = descrizione,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
                ShowInTaskbar = false
            };

            Label lblTitolo = new Label()
            {
                Left = 20,
                Top = 20,
                Text = testo,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular),
                ForeColor = Color.Black
            };

            TextBox txtInput = new TextBox()
            {
                Left = 20,
                Top = 55,
                Width = 395,
                Height = 25,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel pannelloBottoni = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            Button btnOk = new Button()
            {
                Text = "OK",
                Width = 90,
                Height = 32,
                Left = 235,
                Top = 9,
                DialogResult = DialogResult.OK,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;

            Button btnAnnulla = new Button()
            {
                Text = "Annulla",
                Width = 90,
                Height = 32,
                Left = 335,
                Top = 9,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 230, 230),
                ForeColor = Color.FromArgb(64, 64, 64),
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnAnnulla.FlatAppearance.BorderSize = 0;

            pannelloBottoni.Controls.Add(btnOk);
            pannelloBottoni.Controls.Add(btnAnnulla);

            finestra.Controls.Add(lblTitolo);
            finestra.Controls.Add(txtInput);
            finestra.Controls.Add(pannelloBottoni);

            finestra.AcceptButton = btnOk;
            finestra.CancelButton = btnAnnulla;

            txtInput.Select();

            return finestra.ShowDialog(owner) == DialogResult.OK
                ? txtInput.Text
                : string.Empty;
        }
    }
}
