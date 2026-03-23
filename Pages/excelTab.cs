using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace MagazzinoCode.Pages
{
    public partial class excelTab : Form
    {
        private string testo {  get; set; }
        public excelTab()
        {
            InitializeComponent();
            DtExel(); // AVVIO FUNZIONE PER DataGrid VEDO LA TABELLA

            // PlaceHolder dei txtBox
            auth.PlaceHolder(tBpeso, "ins Peso stimato");

            // FUNZIONI ComboBox PER VEDERE OPZIONI
            ComboBoxCod();
            ComboBoxStFisico();
            ComboBoxImballaggio();
            ComboBoxPerkcolo();

            #region :OldBtn
            bntDati.Enabled = false;
            bntDati.Visible = false;

            btnCanc.Enabled = false;
            btnCanc.Visible = false;

            btnExport.Enabled = false;
            btnExport.Visible = false;
            #endregion
        }

        // FUNZIONE PER RIPULIRE TABELLA excel UNA VOLTA ENTRATI NELLA SCHERMATA
        private void TRUNCATE()
        {
            using (var connection = auth.dbCall())
            {
                if (connection.State == ConnectionState.Closed)
                    connection.Open(); // Apro la connessione se era chiusa
                Console.WriteLine($"Stato connesione {connection.State}"); // Mostro stato

                SqlCommand delete = new SqlCommand("TRUNCATE TABLE forexcel;", connection);
                delete.ExecuteNonQuery();
            }
        }
        #region :DataGrid
        public DataTable DtExel()
        {
            DataTable dt = new DataTable(); // DA METTERE QUI PER EVITARE UN .Dispose() della Tabella
            // Richiamo la connessione al MySQL
            using (var connection = auth.dbCall())
            {
                // query richiesta (dove chiedo solo certi dati) & connessione 
                using (SqlCommand qSelc = new SqlCommand("select * FROM forexcel", connection))
                {
                    // Proprietà 'Adapter' che userò per poter riempire la DataGridView
                    using (SqlDataAdapter sda = new SqlDataAdapter(qSelc))
                    {
                        try
                        {
                            dt.Clear(); // Ripulisco
                            sda.Fill(dt); // Riempo con tutti i miei dati
                            dGvExcel.DataSource = dt; // Passo tutto al DataGrid

                            // RENDO NON VISIBILI LE COLONNE CHE DOVRANNO ESSERE INSERITE DAL PROD.
                            dGvExcel.Columns["N. ONU attribuito"].Visible = false; // → N. ONU attribuito
                            dGvExcel.Columns["Classe ADR"].Visible = false;
                            dGvExcel.Columns["Etichette e marcature ADR da applicare su colli"].Visible = false;
                            dGvExcel.Columns["Note Produttore"].Visible = false;

                            //dGvExcel.Columns["id"].HeaderText = "RIF"; ➡️ Cambiata colonna "id" nella Tabella

                            dGvExcel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            // .AutoSizeColumnsMode mi permette invece di dire al mio DataGrid di fare in modo di riempire la tabella (DataGrid) senza avere parti grigie vuote

                            dGvExcel.RowHeadersVisible = false; // rimuove la tabella a Sx con freccietta che permette di selezionare tutta la riga

                        }
                        catch (Exception eX) { Console.WriteLine("Errore: " + eX.Message); }
                        finally { connection.Close(); }
                        return dt;
                    }
                }
            }
        }
        #endregion

        #region :ComboBox

        // TUTTE LE COMBOBOX DI QUESTA WinForm
        private void ComboBoxCod()
        {
            cBcodice.Items.Clear();
            cBcodice.Text = "";

            // LISTA DI VALORI CHE DOVRANNO ESSERE SCELTI
            string[] installs = new string[]
            {
                "15.01.10*",
                "15.02.02*",
                "16.05.06*",
                "20.01.21*",
                "15.02.03",
                "08.03.18",
                "16.02.14",
                "17.04.07",
            };

            // INSERISCO I VALORI DELLA LISTA DENTRO cBunitàMisura PER POI POTERGLI SCEGLIERE
            cBcodice.Items.AddRange(installs);
        }
        private void ComboBoxStFisico()
        {
            cBstFisico.Items.Clear();
            cBstFisico.Text = "";

            // LISTA DI VALORI CHE DOVRANNO ESSERE SCELTI
            string[] installs = new string[] { "Solido", "Liquido" };

            // INSERISCO I VALORI DELLA LISTA DENTRO cBunitàMisura PER POI POTERGLI SCEGLIERE
            cBstFisico.Items.AddRange(installs);
        }
        private void ComboBoxImballaggio()
        {
            cBimballaggi.Items.Clear();
            cBimballaggi.Text = "";

            // LISTA DI VALORI CHE DOVRANNO ESSERE SCELTI
            string[] installs = new string[]
            {
                "Fusto con coperchio da 30 L",
                "Fusto con coperchio da 60 L",
                "Fusto in plastica da 60 L ONU classe 6.2",
                "Tanica 5 L",
                "Tanica 10 L",
                "Tanica 20 L",
                "Big bags 1000 kg per rifiuti non pericolosi",
                "Big bags 1000 kg per rifiuti pericolosi",
                "Cassa cartone omologata PGV83",
                "Cassa cartone omologata PGV84",
                "Cassa cartone omologata PGV86",
                "Casse in cartone omologate di dimensioni varie"
            };

            // INSERISCO I VALORI DELLA LISTA DENTRO cBunitàMisura PER POI POTERGLI SCEGLIERE
            cBimballaggi.Items.AddRange(installs);
        }
        // LE CARATTERISTE PERICOLO HANNO VALORA DA 1 A 14
        // Cambiato quindi da richText a ComboBox
        private void ComboBoxPerkcolo()
        {
            cBpericolo.Items.Clear();
            cBpericolo.Text = "";

            // LISTA DI VALORI CHE DOVRANNO ESSERE SCELTI
            string[] installs = new string[]
            {
                "1",
                "2",
                "3",
                "4",
                "5",
                "6",
                "7",
                "8",
                "9",
                "10",
                "11",
                "12",
                "13",
                "14"
            };

            // INSERISCO I VALORI DELLA LISTA DENTRO cBunitàMisura PER POI POTERGLI SCEGLIERE
            cBpericolo.Items.AddRange(installs);
        }
        #endregion

        // FUNZIONI PER RICERCA/SALVATAGGIO FILE EXCEL
        #region :ExpExcel

        // FUNZIONE PER COMPILARE IL FILE (NERCESSARIO)
        public void CompileTemplate(string templatePath, string outputPath, DataTable dt)
        {
            using (var wb = new XLWorkbook(templatePath))
            {
                var ws = wb.Worksheet(1);

                int startRow = 2; // prima riga compilabile (dipende dal file)

                // DICO OGNI VALORE A COSA CORRISPONDE 
                // 1 equivale alla colonna excel A, 2 → B, 3 → C ...
                Dictionary<string, int> columnMap = new Dictionary<string, int>()
                {
                    { "RIF", 1 },                           // A
                    { "Codice E.E.R", 2 },                  // B
                    { "Caratteristiche di pericolo", 3 },   // C
                    { "Stato Fisico", 4 },                  // D
                    { "Descrizione", 5 },                   // E
                    { "SDS", 6 },                           // F
                    { "Peso stimato", 7 },                  // G
                    { "Annotazioni FIR", 8 },               // H
                    { "Informazioni Imballaggio", 9 },      // I
                    { "N. ONU attribuito", 10 },             // J
                    { "Classe ADR", 11 },                   // K
                    { "Etichette e marcature ADR da applicare su colli", 12 },
                    { "Note Produttore", 13 }               // M
                };

                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    foreach (var map in columnMap)
                    {
                        object value = dt.Rows[r][map.Key];
                        ws.Cell(startRow + r, map.Value).Value = value?.ToString();
                    }
                }

                wb.SaveAs(outputPath);
            }
        }
        
        // In Base a cosa viene sceto nel CODICE E.E.R → mi compare automaticamente la descrizione.
        private void cBcodice_SelectedIndexChanged(object sender, EventArgs e)
        {
            Descrizione();
        }
        // DESCRIZIONE CODICE E.E.R.
        private void Descrizione()
        {
            cBcodice.Focus();
            string valoreSelezionato = cBcodice.SelectedItem?.ToString();

            // CAMBIA IN BASE AL CASO DI SELEZIONE DELLA ComboBox
            switch (valoreSelezionato)
            {
                case "15.01.10*":
                    testo = "imballaggi contenenti residui di sostanze pericolose o contaminati da tali sostanze";
                    break;

                case "15.02.02*":
                    testo = "assorbenti, materiali filtranti (inclusi filtri dell’olio non specificati altrimenti), stracci e indumenti protettivi contaminati da sostanze pericolose";
                    break;

                case "16.05.06*":
                    testo = "sostanze chimiche di laboratorio contenenti o costituite da sostanze pericolose, incluse le miscele";
                    break;

                case "20.01.21*":
                    testo = "tubi fluorescenti e altri rifiuti contenenti mercurio (neon tubolari da lampade a soffitto, lampada xenon-mercurio da strumentazione di laboratorio, termometri manuali contenenti mercurio)";
                    break;

                case "15.02.03":
                    testo = "assorbenti, materiali filtranti, stracci e indumenti protettivi diversi da quelli della voce 15 02 02";
                    break;

                case "08.03.18":
                    testo = "toner per stampa esauriti, diversi da quelli della voce 08 03 17";
                    break;

                case "16.02.14":
                    testo = "apparecchiature fuori uso (RAEE), diverse da quelle delle voci 16 02 09–13";
                    break;

                case "17.04.07":
                    testo = "metalli misti derivanti da attività di laboratorio";
                    break;

                default:
                    testo = "";
                    break;
            }
        }
        #endregion

        // BOTTONE EXPORT EXCEL → NEL DESIGNER
        // POSIZIONE FILE, PRENDO INFO E SALVO
        private void button1_Click(object sender, EventArgs e)
        {
            // NEW BUTTON ⇓⇓⇓
        }

        private void btnCexport_Click(object sender, EventArgs e)
        {
            // MESSAGGIO RICHIESTA, PER CONFERMA ESPORTAZIONE
            if (MessageBox.Show("ATTENZIONE❗\nDopo l'esportazione del Documento Excel\nLe colonne verranno ripulite e i dati cancellati.\nProcedere?",
                "Esportazione file Excel",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // 1️⃣ Selezione file TEMPLATE
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Excel Files (*.xlsx)|*.xlsx";
                ofd.Title = "Seleziona il file TEMPLATE Excel";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                string templatePath = ofd.FileName;

                // 2️⃣ Selezione file di OUTPUT
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Salva il file Excel compilato";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                string outputPath = saveFileDialog.FileName;
                try
                {
                    // 3️⃣ Carico i dati dal database
                    DataTable dataTable = DtExel();

                    // 4️⃣ Compilo il template
                    CompileTemplate(templatePath, outputPath, dataTable);

                    MessageBox.Show("File Excel compilato correttamente!", "Successo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // UNA VOLTA CHE HO ESPORTATO IL FILE L'UTENTE HA I DATI QUINDI POSSO RIPULIRE LA TABELLA
                    TRUNCATE();
                    DtExel();
                }
                catch (Exception eX) { MessageBox.Show($"Errore durante l'esportazione: {eX.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
            {
                MessageBox.Show("Hai selezionato No\nNon verrà esportato nessun file\ned i dati non saranno eliminati.", "Annullato",
                    MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }

        #region :btnDati
        // BTN PER SCRIVERE I DATI
        private void bntDati_Click(object sender, EventArgs e)
        {
            // NEW BUTTON UPDATE ⇓⇓⇓
        }
        private void btnCDatiIn_Click(object sender, EventArgs e)
        {
            // Verifica presenza dati validi.
            if ((cBcodice.Text == "") || (cBstFisico.Text == "") || (tBpeso.Text == "") || (cBimballaggi.Text == ""))
            {
                MessageBox.Show("❗ATTENZIONE❗\n👉Inserisci tutti i campi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // VEDO QUELLO CHE SCRIVONO
                cBcodice.Focus();
                string codice = cBcodice.Text;
                cBstFisico.Focus();
                string fisico = cBstFisico.Text;
                tBpeso.Focus();
                string peso = tBpeso.Text;
                cBimballaggi.Focus();
                string Imballaggi = cBimballaggi.Text;
                cBpericolo.Focus();
                string Pericolo = cBpericolo.Text;

                using (var connection = auth.dbCall())
                {
                    // Verifico la connessione al database
                    Console.WriteLine("Stato connessione: " + connection.State);

                    string query = "insert into [dbo].forexcel" +
                        "([Codice E.E.R], [Caratteristiche di pericolo], [Stato fisico], [Descrizione], [SDS], [Peso stimato], [Annotazioni FIR], [Informazioni Imballaggio])" +
                        "Values (@cod, @per, @fis, @descr, 'vedi file', @kg, '', @imb);";
                    // eseguo comando
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        // SOSTITUISCO I DATI
                        cmd.Parameters.AddWithValue("@cod", codice);
                        cmd.Parameters.AddWithValue("@per", Pericolo);
                        cmd.Parameters.AddWithValue("@fis", fisico);
                        cmd.Parameters.AddWithValue("@descr", testo); // Funzione
                        cmd.Parameters.AddWithValue("@kg", peso);
                        cmd.Parameters.AddWithValue("@imb", Imballaggi);

                        // PROVA CORRETTA ESECUZIONE
                        try
                        {
                            cmd.ExecuteNonQuery(); // Esegui il comando INSERT
                            MessageBox.Show("Inserimento Dati andato a buon fine", "Inserimento", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Ripulisco le mie textBox
                            cBcodice.Items.Clear();
                            cBstFisico.Items.Clear();
                            tBpeso.Clear();
                            cBimballaggi.Items.Clear();
                            cBpericolo.Items.Clear();

                            // Rimetto i PlaceHolder
                            auth.PlaceHolder(tBpeso, "ins Peso stimato");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Errore durante l'inserimento:\n{ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            // Ripulisco le mie textBox
                            cBcodice.Items.Clear();
                            cBstFisico.Items.Clear();
                            tBpeso.Clear();
                            cBimballaggi.Items.Clear();
                            cBpericolo.Items.Clear();
                        }
                    }

                    ComboBoxCod();
                    ComboBoxStFisico();
                    ComboBoxImballaggio();
                    ComboBoxPerkcolo();

                    Console.WriteLine("QUALCOSA è stato inserito!");
                    DtExel();
                }
            }
        }

        // PREVISTO btn DI CANCELLAZIONE RIGA SE FACCIO QUALCHE ERRORE
        private void btnCanc_Click(object sender, EventArgs e)
        {
            // NEW BUTTON UPDATE ⇓⇓⇓
        }
        private void btnCcanDati_Click(object sender, EventArgs e)
        {
            using (var conn = auth.dbCall())
            {
                // Verifico la connessione al database
                Console.WriteLine("Stato connessione: " + conn.State);
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                DataGridViewRow riga = dGvExcel.CurrentRow;

                // Messaggio di Conferma
                if (MessageBox.Show($"Stai per eliminare il Rif  • {(int)riga.Cells["RIF"].Value} •\ndal database in modo permanente.\nConfermi?",
                    "Conferma eliminazione richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Faccio la chiamata al mio SQL passandogli l'id che leggo dalla riga selezionata nella DataGrid
                    string query = $"delete from [dbo].forexcel where RIF = '{(int)riga.Cells["RIF"].Value}';";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        try
                        {
                            cmd.ExecuteNonQuery(); // Esegui il comando INSERT

                            // Conferma Oggetto Cancellato
                            MessageBox.Show("Oggetto Cancellato con Successo", "Cancellazione", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Ripulisco le mie textBox
                            tBpeso.Clear();
                            cBcodice.Items.Clear();
                            cBimballaggi.Items.Clear();
                            cBpericolo.Items.Clear();
                            cBstFisico.Items.Clear();
                        }

                        catch (Exception ex)
                        {
                            MessageBox.Show($"Errore durante l'inserimento:\n{ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            // Ripulisco le mie textBox
                            tBpeso.Clear();
                            cBcodice.Items.Clear();
                            cBimballaggi.Items.Clear();
                            cBpericolo.Items.Clear();
                            cBstFisico.Items.Clear();
                        }
                    }

                }
                // AGGIORNO tableGrid e ComboBox
                DtExel();

                ComboBoxCod();
                ComboBoxStFisico();
                ComboBoxImballaggio();
                ComboBoxPerkcolo();
            }
        }

        #endregion

    }
}
