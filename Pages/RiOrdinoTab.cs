using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MagazzinoCode.Pages
{
    public partial class RiOrdinoTab : Form
    {
        private DataTable dtVisual = new DataTable();
        public RiOrdinoTab()
        {
            InitializeComponent();
            dataGridOrdini();

            // PlaceHolder dei txtBox
            auth.PlaceHolder(tBsearch, "ins nome Prodotto");
            
            // TOLGO IL VECCHIO BOTTONE
            btnMail.Enabled = false;
            btnMail.Visible = false;
        }
        // DATAGRID VIEW
        #region :DataGrid
        private void dataGridOrdini()
        {
            // Richiamo la connessione al MySQL
            using (var connection = auth.dbCall())
            {
                // Connessione & Select tramite query
                using (SqlCommand qSelc = new SqlCommand("select * FROM riordino", connection))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(qSelc))
                    {
                        using (DataTable dt = new DataTable())
                        {
                            dt.Clear(); // Ripulisco
                            sda.Fill(dt); // Riempo con tutti i miei dati
                            dGvOrdini.DataSource = dt; // Passo tutto al DataGrid


                            // PROPRIETA' DataGrid
                            dGvOrdini.Columns["id"].Visible = false;
                            dGvOrdini.Columns["CodFornitore"].HeaderText = "Codice Fornitore";

                            dGvOrdini.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            // .AutoSizeColumnsMode mi permette invece di dire al mio DataGrid di fare in modo di riempire la tabella (DataGrid) senza avere parti grigie vuote

                            dGvOrdini.RowHeadersVisible = false; // rimuove la tabella a Sx con freccietta che permette di selezionare tutta la riga

                            dtVisual = dt; // salva la DataTable nella variabile globale
                        }
                    }
                }
            }
        }

        #endregion

        // RICERCA
        private void tBsearch_TextChanged(object sender, EventArgs e)
        {
            // SE IL TESTO NON CORRISPONDE A COSA C'È SCITTO NEL PLACEHOLDER ALLORA CERCA NEL DATABASE
            if (tBsearch.Text != "ins nome Prodotto")
                dtVisual.DefaultView.RowFilter = "Prodotto LIKE '%" + tBsearch.Text + "%'"; // ATTRAVERSO PRODOTTO
        }
        #region :Mail
        // CONTROLLO NECESSITÀ DI INVIO MAIL (optare per un btn)
        private void ControllaEInviaEmailBtn()
        {
            try
            {   // PROVA A VEDERE SE C'È BISOGNO DI MANDARLA
                if (auth.CiSonoOggettiDaOrdinare())
                {
                    try
                    {
                        if (!auth.InviaEmail()) // CARICA LA FUNZIONE
                            return;
                        else
                            MessageBox.Show("La mail è stata inviata correttamente", "Invio Mail", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception eX)
                    {
                        MessageBox.Show($"Invio mail fallito. Nessun dato modificato.\n{eX.Message}", "Verifica",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                Console.WriteLine("btnInvioMail: Invio Riuscito");
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore con email:\n" + ex.Message, "", MessageBoxButtons.OK, MessageBoxIcon.Error); // Err
            }
        }
        #endregion

        // L'INVIO DELLA MAIL AVVIENE ATTRAVERSO CLICK AL btn
        private void btnMail_Click(object sender, EventArgs e)
        {   // SE PREMUTO PROVA:
            try
            {
                ControllaEInviaEmailBtn();
                // Messaggio di Conferma
            }
            catch (Exception Ex) { MessageBox.Show($"Problema con l'invio Mail:\n{Ex}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnTransparentCustom1_Click(object sender, EventArgs e)
        {
            try
            {
                ControllaEInviaEmailBtn();
                // Messaggio di Conferma
            }
            catch (Exception Ex) { MessageBox.Show($"Problema con l'invio Mail:\n{Ex}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
