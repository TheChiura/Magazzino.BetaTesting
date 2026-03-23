using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MagazzinoCode.Pages
{
    //(igenista dentale berlusconi)
    public partial class SuperUserPage : Form
    {
        #region :Variabili
        private DataTable dtMagazzino = new DataTable();
        FormQ formQuestion; // Variabile 'formQuestion' per RICHIAMARE Ed APRIRE IL FORMQ

        // VARIABILE VALORE CELLA LETTO PRIMA DI MODIFICA
        private static string valoreLetto { get; set; }

        // VERIFICA ISTANZA PAGINE PRESENTE
        private static Pages.excelTab ExcelTopen = null;
        #endregion
        public SuperUserPage()
        {
            InitializeComponent();
            //button2.Visible = true; // Nascondo il btn Ritorno al M.Vetreria
            ControlloDb();


            // PlaceHolder dei txtBox
            auth.PlaceHolder(tbUser, "ins username");
            auth.PlaceHolder(tbNominativo, "ins email");
            auth.PswPlaceHolder(tbPassword, "ins password");

            // FullScreen Completo
            FormBorderStyle = FormBorderStyle.Sizable; // Sizable = WindowedMode None = FullScreen
                                                       // WindowState = FormWindowState.Maximized;
            AutoScaleMode = AutoScaleMode.Dpi;

            // VERIFICO PRESENZA DATI PER PERMESSI
            Console.WriteLine($"log: \n• user: {auth.Variabili.USR};\n• ID: {auth.Variabili.ID};\n• Ruolo: {auth.Variabili.Role}");
            
            // CARICO TABELLE
            dTuser(); // utenti
            OggettiM(); // Mag.Generale

            // Scrivo chi ha effettuato l'accesso, su label.
            lblShowUSR.Text = $"log effettuato da user  ▶️  {auth.Variabili.USR}";

            ComboBox(); // Carico ComboBox Unità di Misura

            #region :btnDeactivate

            //NuovoOggetto
            btnAddObject.Enabled = false;
            btnAddObject.Visible = false;
            //CancellaOggetto
            btnDeleteObject.Enabled = false;
            btnDeleteObject.Visible = false;
            //AggiungiQuantità
            btnAddQ.Enabled = false;
            btnAddQ.Visible = false;
            //Excel
            btnExcel.Enabled = false;
            btnExcel.Visible = false;
            //NuovoUtente
            btnAddNew.Enabled = false;
            btnAddNew.Visible = false;
            //CancellaUtente
            btnDelete.Enabled = false;
            btnDelete.Visible = false;
            //CambiaE-mail
            btnChangeMail.Enabled = false;
            btnChangeMail.Visible = false;
            //CambiaRuolo
            btnChangeRole.Enabled = false;
            btnChangeRole.Visible = false;
            //ButtonRiordino
            button2.Enabled = false;
            button2.Visible = false;
            //TornaMagazzino
            BacKtoMagG.Enabled = false;
            BacKtoMagG.Visible = false;
            #endregion
        }

        private void ControlloDb()
        {
            if (auth.Variabili.DtOrdini.Rows.Count > 0)
            {   // SE APPUNTO HO QUALCOSA ALLORA:
                button2.BackColor = Color.White;
                buttonC2.ColoreSfondo = Color.White;

                button2.Font = new Font("Microsoft Sans Serif", 10);
                buttonC2.Font = new Font("Segoe UI", 11, FontStyle.Bold);

                button2.Text = "Sono presenti oggetti da ordinare"; // Scrivimelo
                buttonC2.Testo = "Sono presenti oggetti da ordinare";

                button2.ForeColor = Color.Red; // in rosso
                buttonC2.ColoreTesto = Color.Red;

                // e permettimi di utilizzare il button
                button2.Enabled = true;
                buttonC2.Enabled = true;
            }
            else
            {
                // Niente? allora non rendo utilizzabile il btn
                button2.BackColor = Color.White;
                buttonC2.ColoreSfondo = Color.White;

                button2.Font = new Font("Microsoft Sans Serif", 10);
                buttonC2.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                button2.Text = "Non sono presenti oggetti da ordinare";
                buttonC2.Testo = "Non sono presenti oggetti da ordinare";

                button2.ForeColor = Color.Black;
                buttonC2.ColoreTesto = Color.Black;

                button2.Enabled = false;
                buttonC2.Enabled = false;
            }
        }
        #region :DataGrids
        // DataGrid DEI MIEI PRODOTTI NEL MAGAZZINO
        private void OggettiM()
        {
            // Associando il DataGrid interessato al auth.DtMag
            auth.DtMag(dGvProdotti);

            // Non mostro né "id"
            dGvProdotti.Columns["id"].Visible = true;
            dGvProdotti.Columns["Ordinato"].HeaderText = $"P. Ordinati,\nin Arrivo";
            // SOSTITUISCO NOME
            dGvProdotti.Columns["LimiteRiordino"].HeaderText = "Limite per Riordino";
            dGvProdotti.Columns["CodFornitore"].HeaderText = "Codice Fornitore";
            dGvProdotti.Columns["UltimoGAD"].HeaderText = "Ultimo G.A.D";
            // .Columns mi permette di prendere una colonna della mia chiamata al DataBase e decidere se vederla o no

            dGvProdotti.Columns["Quantità"].ReadOnly = true;
            dGvProdotti.Columns["Ordinato"].ReadOnly = true;
            dGvProdotti.Columns["Scadenza"].ReadOnly = true;
            // dGvProdotti.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // .AutoSizeColumnsMode mi permette invece di dire al mio DataGrid di fare in modo di riempire la tabella (DataGrid) senza avere parti grigie vuote

            dGvProdotti.RowHeadersVisible = false; // rimuove la tabella a Sx con freccietta che permette di selezionare tutta la riga

            dtMagazzino = auth.Variabili.DtMagazzino;
        }
        // DataGrid DEI DATI NELLA MIA TABELLA USER
        private void dTuser()
        {
            // Apro connessione SQL Server
            using (var connection = auth.dbCall())
            {
                // query richiesta al mio Server
                using (SqlCommand qSelc = new SqlCommand("select * FROM [listuser];", connection))
                {
                    // Proprietà 'Adapter' che userò per poter riempire la DataGridView
                    using (SqlDataAdapter sda = new SqlDataAdapter(qSelc))
                    {
                        using (DataTable dt = new DataTable())
                        {
                            dt.Clear();
                            sda.Fill(dt); // Riempo con tutti i miei dati
                            dGvDataBase.DataSource = dt; // Passo tutto al DataGrid

                            // CAMBI DEI TESTI
                            dGvDataBase.Columns["id_user"].HeaderText = $"N.";
                            dGvDataBase.Columns["usr"].HeaderText = $"Utente";
                            dGvDataBase.Columns["pwd"].HeaderText = $"password";

                            // PROPRIETA' DataGrid
                            dGvDataBase.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            dGvDataBase.RowHeadersVisible = false;
                        }
                    }

                }

            }
        }
        #endregion

        // ADD NEW USER
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            // NEW BUTTON ⇓⇓⇓
        }
        private void btnCnewUser_Click(object sender, EventArgs e)
        {
            // Verifica presenza dati validi --> se uno di questi (OR == ||)
            if ((tbUser.Text == "") || (tbPassword.Text == "") || (tbNominativo.Text == "") ||
                (tbUser.Text == "ins username") || (tbPassword.Text == "ins password") || (tbNominativo.Text == "ins email"))
            {
                MessageBox.Show("❗ATTENZIONE❗\n👉Inserisci oggetti validi.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                // SE SEI ARRIVATO A QUESTA SCHERMATA
                // PUOI AGGIUNGERE UN UTENTE A QUESTA LISTA

                // Focus delle mie TextBox e creo variabili string per imagazzinare i miei dati
                tbUser.Focus();
                string usrN = tbUser.Text;
                tbPassword.Focus();
                string pss = tbPassword.Text;
                tbNominativo.Focus();
                string nom = tbNominativo.Text;

                using (var conn = auth.dbCall())
                {
                    // Verifico la connessione al database
                    Console.WriteLine("Stato connessione: " + conn.State);

                    // Inserisci dentro la tabella utenti:
                    string query = "INSERT INTO [dbo].[listuser] (usr, pwd, email) VALUES (@u, @p, @n);";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // SOSTITUISCO I DATI
                        cmd.Parameters.AddWithValue("@u", usrN);
                        cmd.Parameters.AddWithValue("@p", pss);
                        cmd.Parameters.AddWithValue("@n", nom);

                        // PROVA CORRETTA ESECUZIONE
                        try
                        {
                            cmd.ExecuteNonQuery(); // Esegui il comando INSERT
                            MessageBox.Show("Inserimento riuscito", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                            // Ripulisco le mie textBox
                            tbUser.Clear();
                            tbPassword.Clear();
                            tbNominativo.Clear();

                            // Rimetto i PlaceHolder
                            auth.PlaceHolder(tbUser, "ins username");
                            auth.PlaceHolder(tbNominativo, "ins email");
                            auth.PswPlaceHolder(tbPassword, "ins password");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Errore durante l'inserimento,\ncontrolla se:\n • Hai inserito Duplicati", "Non inserito", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                            // Ripulisco le mie textBox
                            tbUser.Clear();
                            tbPassword.Clear();
                            tbNominativo.Clear();
                        }
                    }

                    // AGGIORNO sempre il tableGrid
                    dTuser();
                }
            }
        }

        #region :DeleteUser
        public static int ruololetto { get; set; } // RUOLO NO STRING MA INT32
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // NEW BUTTON ⇓⇓⇓
        }
        private void btnCdeleteUser_Click(object sender, EventArgs e)
        {
            using (var conn = auth.dbCall())
            {
                // Verifico la connessione al database
                Console.WriteLine("Stato connessione: " + conn.State);
                if (conn.State == ConnectionState.Closed)
                    conn.Open();
                DataGridViewRow riga = dGvDataBase.CurrentRow; // LEGGO LA CELLA SELEZIONATA

                ruololetto = (int)riga.Cells["ruolo"].Value;
                if (ruololetto == 2)
                {
                    // NON PUOI CANCELLARE GLI UTENTI CON QUESTO RUOLO
                    MessageBox.Show("Non puoi cancellare questo Utente", "Richiesta non eseguita",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
                }
                else
                {
                    string CurrentLog = auth.Variabili.USR; // UTENTE LOGGATO AL MOMENTO
                    if ((string)riga.Cells["usr"].Value == CurrentLog)

                    {
                        // NON PUOI AUTO-CANCELLARTI
                        MessageBox.Show("Non puoi cancellarti da solo!\nQuesto comporterebbe log out", "Richiesta non eseguita",
                            MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        // PUOI CANCELLARE L'UTENTE SELEZIONATO

                        // Messaggio di Conferma
                        if (MessageBox.Show($"Stai per eliminare l'utente\n • {(string)riga.Cells["usr"].Value} • in modo permanente.\nConfermi?",
                            "Conferma eliminazione richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        // RICHIEDO LA CONFERMA, SE LA RISPOSTA DEL DIALOGO E' 'Sì' ALLORA:
                        {
                            // INZIO IL MIO DELETE

                            // Faccio la chiamata al mio SQL passandogli l'id che leggo dalla riga selezionata nella DataGrid
                            string query = $"delete from [dbo].[listuser] where id_user = '{(int)riga.Cells["id_user"].Value}';";
                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                try
                                {
                                    cmd.ExecuteNonQuery(); // Esegui il comando INSERT

                                    MessageBox.Show("Utente Cancellato con successo", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                                    // Ripulisco le mie textBox
                                    tbUser.Clear();
                                    tbPassword.Clear();
                                    tbNominativo.Clear();

                                    // Rimetto i PlaceHolder
                                    auth.PlaceHolder(tbUser, "ins username");
                                    auth.PlaceHolder(tbNominativo, "ins email");
                                    auth.PswPlaceHolder(tbPassword, "ins password");
                                }

                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Errore durante la cancellazione: {ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                    // Ripulisco le mie textBox
                                    tbUser.Clear();
                                    tbPassword.Clear();
                                    tbNominativo.Clear();
                                }
                            }

                        }
                        // AGGIORNO sempre il tableGrid
                        dTuser();
                    }
                }
            }
        }
        #endregion

        private void BackToMagVet_Click(object sender, EventArgs e)
        {
            /*
             * OLDS
            // Bottone Per Reindirizzamento verso magazzino Vetreria
            Console.WriteLine("Tornando verso Magazzino Vetreria");*/
        }

        private void buttonC2_Click(object sender, EventArgs e)
        {
            if (auth.Variabili.RiOpen == null || auth.Variabili.RiOpen.IsDisposed)
            {
                // Per Aprire schermata 'RiOrdino.cs'
                auth.Variabili.RiOpen = new Pages.RiOrdinoTab();

                auth.Variabili.RiOpen.Show(); // Aprirlo
            }
            else
                auth.Variabili.RiOpen.BringToFront();
        }

        private void BacKtoMagG_Click(object sender, EventArgs e)
        {
            // Bottone Per Reindirizzamento verso magazzino Generale

            Console.WriteLine("Tornando verso Magazzino Generale");
            Pages.DataBasePage Open = new Pages.DataBasePage();

            //Open.Show();
            this.Close(); // Chiudo questa schermata
                          // NO .Hide() PERCHé NON CHIUDE MA NASCONDE ➡️ Errore con: private static Pages.SuperUserPage SuserPageOpen = null;
        }
        private void btnTransparentCustom1_Click(object sender, EventArgs e)
        {
            Pages.DataBasePage Open = new Pages.DataBasePage();

            //Open.Show();
            this.Close();
        }

        #region :Searching
        private void tbOggetto_TextChanged(object sender, EventArgs e)
        {
            if (checkBoxRicerca.Checked)
            {
                // Disabilita temporaneamente la ricerca su altri campi, se necessario sostituisci il testo
                tbPosizione.Enabled = false;
                tbCodice.Enabled = false;
                tbQuantità.Enabled = false;
                cBunitàMisura.Enabled = false;
                tBcodiceFor.Enabled = false;
                tBFornitore.Enabled = false;

                tbPosizione.Text = "";
                tbCodice.Text = "";
                tbQuantità.Text = "";
                cBunitàMisura.Text = "";
                tBcodiceFor.Text = "";
                tBFornitore.Text = "";

                // Filtro ricerca nella collonna Prodotti
                dtMagazzino.DefaultView.RowFilter = "Prodotto LIKE '%" + tbOggetto.Text + "%'";

                // Se il filtro non trova nessun risultato, puoi visualizzare un messaggio
                if (dtMagazzino.DefaultView.Count == 0)
                {
                    MessageBox.Show("Nessun risultato trovato");
                }

                // If (tbProdotto == empty) --> turn on all the txtBox
                if (tbOggetto.Text == "")
                {
                    tbPosizione.Enabled = true;
                    tbCodice.Enabled = true;
                    tbQuantità.Enabled = true;
                    cBunitàMisura.Enabled = true;
                    tBcodiceFor.Enabled = true;
                    tBFornitore.Enabled = true;
                }
            }
            else
            {
                Console.WriteLine("aspettando inserimento Oggetto al SQL");
            }
        }

        private void tbPosizione_TextChanged(object sender, EventArgs e)
        {
            if (checkBoxRicerca.Checked)
            {
                // Disabilita temporaneamente la ricerca su altri campi, se necessario
                tbCodice.Enabled = false;
                tbQuantità.Enabled = false;
                cBunitàMisura.Enabled = false;
                tbOggetto.Enabled = false;
                tBcodiceFor.Enabled = false;
                tBFornitore.Enabled = false;

                tbCodice.Text = "";
                tbQuantità.Text = "";
                cBunitàMisura.Text = "";
                tbOggetto.Text = "";
                tBcodiceFor.Text = "";
                tBFornitore.Text = "";

                // Filtro ricerca nella collonna Posizione
                dtMagazzino.DefaultView.RowFilter = "Posizione LIKE '%" + tbPosizione.Text + "%'";

                // Se il filtro non trova nessun risultato, puoi visualizzare un messaggio
                if (dtMagazzino.DefaultView.Count == 0)
                {
                    MessageBox.Show("Nessun risultato trovato");
                }

                // If (tbPosizione == empty) turn on --> all the txtBox
                if (tbPosizione.Text == "")
                {
                    tbCodice.Enabled = true;
                    tbQuantità.Enabled = true;
                    cBunitàMisura.Enabled = true;
                    tbOggetto.Enabled = true;
                    tBcodiceFor.Enabled = true;
                    tBFornitore.Enabled = true;
                }
            }
            else
            {
                Console.WriteLine("aspettando inserimento Oggetto al SQL");
            }
        }

        private void tbCodice_TextChanged(object sender, EventArgs e)
        {
            if (checkBoxRicerca.Checked)
            {
                // Disabilita temporaneamente la ricerca su altri campi, se necessario
                tbQuantità.Enabled = false;
                cBunitàMisura.Enabled = false;
                tbOggetto.Enabled = false;
                tbPosizione.Enabled = false;
                tBcodiceFor.Enabled = false;
                tBFornitore.Enabled = false;

                tbQuantità.Text = "";
                cBunitàMisura.Text = "";
                tbOggetto.Text = "";
                tbPosizione.Text = "";
                tBcodiceFor.Text = "";
                tBFornitore.Text = "";

                // Filtro ricerca nella collonna Codice
                dtMagazzino.DefaultView.RowFilter = "Codice LIKE '%" + tbCodice.Text + "%'";

                // Se il filtro non trova nessun risultato, puoi visualizzare un messaggio
                if (dtMagazzino.DefaultView.Count == 0)
                {
                    MessageBox.Show("Nessun risultato trovato");
                }

                // If (tbCodice == empty) turn on --> all the txtBox
                if (tbCodice.Text == "")
                {
                    tbQuantità.Enabled = true;
                    cBunitàMisura.Enabled = true;
                    tbOggetto.Enabled = true;
                    tbPosizione.Enabled = true;
                    tBcodiceFor.Enabled = true;
                    tBFornitore.Enabled = true;
                }
            }
            else
            {
                Console.WriteLine("aspettando inserimento Oggetto al SQL");
            }

        }
        // SEARCHING VIA CODICE FORNITORE
        private void tBcodiceFor_TextChanged(object sender, EventArgs e)
        {
            if (checkBoxRicerca.Checked)
            {
                // Disabilita temporaneamente la ricerca su altri campi, se necessario
                tbQuantità.Enabled = false;
                cBunitàMisura.Enabled = false;
                tbOggetto.Enabled = false;
                tbPosizione.Enabled = false;
                tbCodice.Enabled = false;
                tBFornitore.Enabled = false;

                tbQuantità.Text = "";
                cBunitàMisura.Text = "";
                tbOggetto.Text = "";
                tbPosizione.Text = "";
                tbCodice.Text = "";
                tBFornitore.Text = "";

                // Filtro ricerca nella collonna Codice
                dtMagazzino.DefaultView.RowFilter = "CodFornitore LIKE '%" + tBcodiceFor.Text + "%'";

                // Se il filtro non trova nessun risultato, puoi visualizzare un messaggio
                if (dtMagazzino.DefaultView.Count == 0)
                {
                    MessageBox.Show("Nessun risultato trovato");
                }

                // If (tbCodice == empty) turn on --> all the txtBox
                if (tBcodiceFor.Text == "")
                {
                    tbQuantità.Enabled = true;
                    cBunitàMisura.Enabled = true;
                    tbOggetto.Enabled = true;
                    tbPosizione.Enabled = true;
                    tbCodice.Enabled = true;
                    tBFornitore.Enabled = true;
                }
            }
            else
            {
                Console.WriteLine("aspettando inserimento Oggetto al SQL");
            }
        }
        // SEARCHING VIA FORNITORE
        private void tBFornitore_TextChanged(object sender, EventArgs e)
        {
            if (checkBoxRicerca.Checked)
            {
                // Disabilita temporaneamente la ricerca su altri campi, se necessario
                tbQuantità.Enabled = false;
                cBunitàMisura.Enabled = false;
                tbOggetto.Enabled = false;
                tbPosizione.Enabled = false;
                tbCodice.Enabled = false;
                tBcodiceFor.Enabled = false;

                tbQuantità.Text = "";
                cBunitàMisura.Text = "";
                tbOggetto.Text = "";
                tbPosizione.Text = "";
                tbCodice.Text = "";
                tBcodiceFor.Text = "";

                // Filtro ricerca nella collonna Codice
                dtMagazzino.DefaultView.RowFilter = "Fornitore LIKE '%" + tBFornitore.Text + "%'";

                // Se il filtro non trova nessun risultato, puoi visualizzare un messaggio
                if (dtMagazzino.DefaultView.Count == 0)
                {
                    MessageBox.Show("Nessun risultato trovato");
                }

                // If (tbCodice == empty) turn on --> all the txtBox
                if (tBFornitore.Text == "")
                {
                    tbQuantità.Enabled = true;
                    cBunitàMisura.Enabled = true;
                    tbOggetto.Enabled = true;
                    tbPosizione.Enabled = true;
                    tbCodice.Enabled = true;
                    tBcodiceFor.Enabled = true;
                }
            }
            else
            {
                Console.WriteLine("aspettando inserimento Oggetto al SQL");
            }
        }

        #endregion

        // COMBOBOX: quando seleziono una delle unità di misura mi conferma la selezione
        private void cBunitàMisura_DropDown(object sender, EventArgs e)
        {
            cBunitàMisura.Focus();

            Console.WriteLine($"Hai selezionato: • {cBunitàMisura.Text} • per la tua unità di misura");

        }

        #region :ObjectButtons
        // NUOVO PROGETTO
        private void btnAddObject_Click(object sender, EventArgs e)
        {
            // BUTTON MODIFICATO ⇓⇓⇓
        }
        private void btnCnewObject_Click(object sender, EventArgs e)
        {
            if ((tbOggetto.Text == "") || (tbPosizione.Text == "") || (tbCodice.Text == "") || (tbQuantità.Text == "") || (cBunitàMisura.Text == ""))
            {
                MessageBox.Show("❗ATTENZIONE❗\nDevi riempire i sequenti campi:" +
                    "\n• Prodotto" +
                    "\n• Posizione" +
                    "\n• Codice" +
                    "\n• Quantità" +
                    "\n• Unità di Misura" +
                    "\nSe un valore di questi è mancante inseriscilo", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                if (auth.Variabili.Role == "1" || auth.Variabili.Role == "2")
                {
                    tbOggetto.Focus();
                    string oggetto = tbOggetto.Text;
                    tbPosizione.Focus();
                    string position = tbPosizione.Text;
                    tbCodice.Focus();
                    string codice = tbCodice.Text;

                    // Quantità corrisponde a DECIMAL() nel SQL
                    tbQuantità.Focus();
                    string quantità = tbQuantità.Text;
                    decimal qnt = Convert.ToDecimal(quantità); // Necessito quindi di conversione

                    cBunitàMisura.Focus();
                    string uMisura = cBunitàMisura.Text;
                    txtDescrizione.Focus();
                    string note = txtDescrizione.Text;
                    tBcodiceFor.Focus();
                    string codFornitore = tBcodiceFor.Text;
                    tBFornitore.Focus();
                    string Fornitore = tBFornitore.Text;

                    // INIZIO RIORDINO
                    label1.Focus();
                    string limiteRdefault = ""; // creo variabile string per inserimento limite di riordine

                    if (MessageBox.Show("Aggiungere un Limite riordino?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // creo variabile che mi risponde solo true o false
                        bool avanza = false;
                        while (avanza == false) // 'avanzata' mi permette di uscire dal ciclo while
                        {
                            // RICHIAMO E APRO IL FORMQ
                            formQuestion = new FormQ("Valore limite riordino del prodotto"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                            formQuestion.tBinput.Text = "";
                            formQuestion.Text = "Inserimento Limite Riordino";
                            formQuestion.tBinput.MaxLength = 70;
                            if (formQuestion.ShowDialog() == DialogResult.OK)
                            {
                                if (formQuestion.tBinput.Text == "")
                                {
                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                    avanza = false;
                                }
                                else
                                {
                                    limiteRdefault = formQuestion.tBinput.Text; // Sostituisci con quello che c'è scritto
                                    avanza = true; // Avanza
                                }
                            }
                            else
                            {
                                limiteRdefault = "0";

                                avanza = true; // avanza
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Hai selezionato di no!\nVerrà assegnato limite Riordino di base", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        limiteRdefault = "0"; // Restituisci -1
                    }

                    // RICHIAMO LA CONNESSIONE
                    using (var conn = auth.dbCall())
                    {
                        // Verifico la connessione al database
                        Console.WriteLine("Stato connessione: " + conn.State);
                        if (conn.State == ConnectionState.Closed)
                            conn.Open();

                        string query = "INSERT INTO [dbo].[magazzino] (Prodotto, Quantità, Misura, Posizione, Codice, CodFornitore, Fornitore, Descrizione, LimiteRiordino) VALUES(@o, @q, @u, @p, @c, @cf, @f, @d, @l);";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            // VALUES(@o, @q, @u, @p, @c, @d)
                            cmd.Parameters.AddWithValue("@o", oggetto); // UNICO
                            cmd.Parameters.Add("@q", SqlDbType.Decimal).Value = qnt; // Mi assicuro che passi un valore 'DECIMAL()' al MySQL
                            cmd.Parameters.AddWithValue("@u", uMisura);
                            cmd.Parameters.AddWithValue("@p", position);
                            cmd.Parameters.AddWithValue("@c", codice); // UNICO
                            cmd.Parameters.AddWithValue("@cf", codFornitore);
                            cmd.Parameters.AddWithValue("@f", Fornitore);
                            cmd.Parameters.AddWithValue("@d", note);
                            cmd.Parameters.Add("@l", SqlDbType.Decimal).Value = limiteRdefault;

                            try
                            {
                                cmd.ExecuteNonQuery();

                                // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:
                                // Passo oggetto & quantità
                                auth.WrtLog(oggetto, Convert.ToDecimal(quantità), "Nuovo Oggetto");
                                // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                Console.WriteLine("aggiornando Log ...");

                                MessageBox.Show("Inserimento riuscito", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Ripulisco le mie textBox
                                tbOggetto.Clear();
                                tbPosizione.Clear();
                                tbCodice.Clear();
                                tbQuantità.Clear();
                                txtDescrizione.Clear();
                                cBunitàMisura.Items.Clear();
                                tBcodiceFor.Clear();
                                tBFornitore.Clear();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Errore durante l'inserimento: {ex.Message}", "Non inserito", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                                // Ripulisco le mie textBox
                                tbOggetto.Clear();
                                tbPosizione.Clear();
                                tbCodice.Clear();
                                tbQuantità.Clear();
                                txtDescrizione.Clear();
                                cBunitàMisura.Items.Clear();
                                tBcodiceFor.Clear();
                                tBFornitore.Clear();
                            }
                        }

                        // AGGIORNO tableGrid
                        OggettiM();
                        auth.DtRiordino();

                        ComboBox();
                    }
                }
                else // SENZA RUOLO "1":
                {
                    // Ripulisco le textBox
                    tbOggetto.Clear();
                    tbPosizione.Clear();
                    tbCodice.Clear();
                    tbQuantità.Clear();
                    txtDescrizione.Clear();
                    cBunitàMisura.Items.Clear();
                    tBcodiceFor.Clear();
                    tBFornitore.Clear();

                    // Mostro MessageBox
                    MessageBox.Show("❗NECESSITA DI PERMESSI❗\n\nNon puoi eseguire questa operazione con gli attuali permessi", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
        }
        // DELETE DEGLI OGGETTI
        private void btnDeleteObject_Click(object sender, EventArgs e)
        {
            // BUTTON AGGIORNATO ⇓⇓⇓
        }
        private void btnCdeleteObj_Click(object sender, EventArgs e)
        {
            if (auth.Variabili.Role == "1" || auth.Variabili.Role == "2")
            {
                using (var conn = auth.dbCall())
                {
                    // Verifico la connessione al database
                    Console.WriteLine("Stato connessione: " + conn.State);
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    DataGridViewRow riga = dGvProdotti.CurrentRow;

                    // Messaggio di Conferma
                    if (MessageBox.Show($"Stai per eliminare • {(string)riga.Cells["Prodotto"].Value} •\ndal database in modo permanente.\nConfermi?",
                        "Conferma eliminazione richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    // RICHIEDO LA CONFERMA, SE LA RISPOSTA DEL DIALOGO E' 'Sì' ALLORA:
                    {
                        // INZIO IL MIO DELETE

                        // Faccio la chiamata al mio SQL passandogli l'id che leggo dalla riga selezionata nella DataGrid
                        string query = $"delete from [dbo].[magazzino] where id = '{(int)riga.Cells["id"].Value}';";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            try
                            {
                                cmd.ExecuteNonQuery(); // Esegui il comando INSERT

                                // SEZIONE PER UPDATE CRONOLOGIA MOVIMENTI
                                // Passo oggetto & quantità utilizzando il metodo visto nella comunicazione nella sezione di ricerca
                                auth.WrtLog((string)riga.Cells["Prodotto"].Value, (decimal)riga.Cells["Quantità"].Value, "Canc. Oggetto");
                                // Questi dati saranno quelli che finiranno nella sezione di log del file auth.cs
                                // Grazie a ciò avrò un recistro sui movimenti effettuati
                                Console.WriteLine("aggiornando Log ...");

                                // Conferma Oggetto Cancellato
                                MessageBox.Show("Oggetto Cancellato con Successo", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Ripulisco le mie textBox
                                tbOggetto.Clear();
                                tbPosizione.Clear();
                                tbCodice.Clear();
                                tbQuantità.Clear();
                                txtDescrizione.Clear();
                                cBunitàMisura.Items.Clear();
                                tBcodiceFor.Clear();
                                tBFornitore.Clear();
                            }

                            catch (Exception ex)
                            {
                                MessageBox.Show($"Errore durante l'inserimento: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                // Ripulisco le mie textBox
                                tbOggetto.Clear();
                                tbPosizione.Clear();
                                tbCodice.Clear();
                                tbQuantità.Clear();
                                txtDescrizione.Clear();
                                cBunitàMisura.Items.Clear();
                                tBcodiceFor.Clear();
                                tBFornitore.Clear();
                            }
                        }

                    }
                    // AGGIORNO tableGrid e ComboBox
                    OggettiM();

                    ComboBox();
                }
            }
            else // SENZA RUOLO "1":
            {
                // Ripulisco le textBox
                tbOggetto.Clear();
                tbPosizione.Clear();
                tbCodice.Clear();
                tbQuantità.Clear();
                txtDescrizione.Clear();
                cBunitàMisura.Items.Clear();
                tBcodiceFor.Clear();
                tBFornitore.Clear();

                // Mostro MessageBox
                MessageBox.Show("❗Non hai i Permessi❗\n\nNon puoi effettuare questa operazione", "", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        // OGGETTI ORDINATI
        private void btnAddQ_Click(object sender, EventArgs e)
        {
            // NEW BUTTON ⇓⇓⇓
        }
        private void btnCaddQuantity_Click(object sender, EventArgs e)
        {
            try
            {
                // richiamo connessione
                using (var connection = auth.dbCall())
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    DataGridViewRow riga = dGvProdotti.CurrentRow;

                    decimal deafult = Convert.ToDecimal(0.00);
                    if ((decimal)riga.Cells["Ordinato"].Value != deafult)
                    {
                        // SE PRESENTE CHIEDO PRIMA UNA CONFERMA PRIMA DI PROCEDERE:
                        if (MessageBox.Show($"È già presente un ordine per {(string)riga.Cells["Prodotto"].Value}.\nVuoi comunque procedere con un altro ordine?",
                            "Conferma Ordine", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            // PRENDO IL VALORE CHE è PRESENTE NELLA CASELLA
                            decimal oldvalue = (decimal)riga.Cells["Ordinato"].Value;
                            Console.WriteLine(oldvalue);

                            decimal value; // variabile per imagazzinare ciò che ho scritto

                            bool avanzGia = false;
                            while (avanzGia == false)
                            {
                                // RICHIAMO E APRO IL FORMQ E CHIEDO QUANTO HO ORDINATO
                                formQuestion = new FormQ($"Q. di {(string)riga.Cells["Prodotto"].Value} da Ordinare:"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                                formQuestion.tBinput.Text = "";
                                formQuestion.Text = $"Oggetto Selezionato: {(string)riga.Cells["Prodotto"].Value}";
                                formQuestion.tBinput.MaxLength = 70;
                                if (formQuestion.ShowDialog() == DialogResult.OK)
                                // PRENDO VALORE E:
                                {
                                    if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                    //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                    {
                                        MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                        avanzGia = false;
                                    }
                                    else
                                    // LEGGO VALORE INSERITO
                                    {
                                        string quantità = formQuestion.tBinput.Text;
                                        value = Convert.ToDecimal(quantità); // Sostituisci con quello che c'è scritto

                                        // RIPORTO RISULATO IN OUTPUT
                                        Console.WriteLine($"Letto: {value}");


                                        // FACCIO CHIAMATA UPDATE
                                        string queryUpdate = $"UPDATE [dbo].[magazzino] SET Ordinato = @Od WHERE (id = @pos);";

                                        decimal RisDecimal = oldvalue + value; // CONVERTO VALORE PER CORRETTO INSERIMENTO
                                                                               // il valore Ordinato nel MySQL equivale a un DECIMAL()
                                        using (SqlCommand cmd = new SqlCommand(queryUpdate, connection))
                                        {
                                            // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                            cmd.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                            cmd.Parameters.Add("@Od", SqlDbType.Decimal).Value = RisDecimal;

                                            // PROVA CORRETTO INSERIMENTO GAD
                                            try
                                            {
                                                cmd.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                if (MessageBox.Show($"Devi aggiungere un G.A.D\na  • {(string)riga.Cells["Prodotto"].Value} • ?\nConfermi?",
                                                    "G.A.D", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                                {
                                                    bool avanzGad = false;
                                                    while (avanzGad == false)
                                                    {
                                                        // RICHIAMO E APRO IL FORMQ E CHIEDO QUANTO HO ORDINATO
                                                        formQuestion = new FormQ($"ins. G.A.D per {(string)riga.Cells["Prodotto"].Value}:"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                                                        formQuestion.tBinput.Text = "";
                                                        formQuestion.Text = $"G.A.D";
                                                        formQuestion.tBinput.MaxLength = 70;
                                                        if (formQuestion.ShowDialog() == DialogResult.OK)
                                                        {
                                                            if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                                            //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                                            {
                                                                MessageBox.Show("Devi scrivere qualcosa per poter confermare", "ins. G.A.D", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                                                avanzGad = false;
                                                            }
                                                            else
                                                            // LEGGO VALORE INSERITO
                                                            {
                                                                string ins = formQuestion.tBinput.Text;

                                                                // RIPORTO RISULATO IN OUTPUT
                                                                Console.WriteLine($"Letto: {ins}");


                                                                // FACCIO CHIAMATA UPDATE
                                                                string queryUpGAD = $"UPDATE [dbo].[magazzino] SET UltimoGAD = @gad WHERE (id = @pos);";
                                                                using (SqlCommand UpGad = new SqlCommand(queryUpGAD, connection))
                                                                {
                                                                    // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                                                    UpGad.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                                                    UpGad.Parameters.AddWithValue("@gad", ins);

                                                                    // PROVA CORRETTA ESECUZIONE
                                                                    try
                                                                    {
                                                                        UpGad.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                                        MessageBox.Show("G.A.D inserito", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                                                        avanzGad = true;
                                                                    }
                                                                    // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                                                    catch (Exception ex) { MessageBox.Show($"Errore G.A.D: {ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error); avanzGad = true; }
                                                                }
                                                            }
                                                        }
                                                        else { MessageBox.Show("Inserimento G.A.D annullato\nNessun G.A.D inserito!", "Annullata", MessageBoxButtons.OK, MessageBoxIcon.Stop); avanzGad = true; }
                                                    }
                                                }
                                                else
                                                {
                                                    MessageBox.Show("Nessun G.A.D inserito", "Movimento annullato", MessageBoxButtons.OK, MessageBoxIcon.Information); // Sottraggo 0
                                                }
                                                // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:

                                                // Passo oggetto & quantità
                                                auth.WrtLog((string)riga.Cells["Prodotto"].Value, RisDecimal, "Ordine Aggiuntivo");
                                                // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                                Console.WriteLine("aggiornando Log ...");

                                                MessageBox.Show("Inserimento Ordine Effettuato", "Riuscito", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente

                                                avanzGia = true;
                                            }
                                            // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                            catch (Exception ex) { MessageBox.Show($"Errore Quantità Ordine: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); avanzGia = true; }
                                            OggettiM();
                                        }
                                    }
                                }

                                else
                                {
                                    MessageBox.Show("Nessun valore inserito: quantità 0", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // Sottraggo 0
                                    avanzGia = true;
                                }
                            }
                        } //FINE if richiesta aggiunta ordine (presenza di ordine)
                        else { MessageBox.Show("Hai premunto No\nNon è stato fatto nessun movimento", "Annullato", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                    }
                    else // NESSUN VALORE Già PRESENTE VUOLE FARE UN ORDINE NUOVO
                    {
                        // CREO:
                        decimal value; // variabile per imagazzinare ciò che ho scritto

                        // RICHIAMO E APRO IL FORMQ E CHIEDO QUANTO HO ORDINATO
                        formQuestion = new FormQ($"Q. di {(string)riga.Cells["Prodotto"].Value} da Ordinare:"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                        formQuestion.tBinput.Text = "";
                        formQuestion.Text = $"Oggetto Selezionato: {(string)riga.Cells["Prodotto"].Value}";
                        formQuestion.tBinput.MaxLength = 70;
                        if (formQuestion.ShowDialog() == DialogResult.OK)
                        // PRENDO VALORE E:
                        {
                            if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                            //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                            {
                                MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else
                            // LEGGO VALORE INSERITO
                            {
                                string quantità = formQuestion.tBinput.Text;
                                value = Convert.ToDecimal(quantità); // Sostituisci con quello che c'è scritto

                                // RIPORTO RISULATO IN OUTPUT
                                Console.WriteLine($"Letto: {value}");


                                // FACCIO CHIAMATA UPDATE
                                string queryUpdate = $"UPDATE [dbo].[magazzino] SET Ordinato = @Od WHERE (id = @pos);";

                                decimal RisDecimal = Convert.ToDecimal(value); // CONVERTO VALORE PER CORRETTO INSERIMENTO
                                                                               // il valore Ordinato nel MySQL equivale a un DECIMAL()
                                using (SqlCommand cmd = new SqlCommand(queryUpdate, connection))
                                {
                                    // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                    cmd.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                    cmd.Parameters.Add("@Od", SqlDbType.Decimal).Value = RisDecimal;

                                    // PROVA CORRETTA ESECUZIONE
                                    try
                                    {
                                        cmd.ExecuteNonQuery(); // Esegui il comando UPDATE

                                        if (MessageBox.Show($"Devi aggiungere un G.A.D a\n• {(string)riga.Cells["Prodotto"].Value} •  ?\nConfermi?",
                                            "G.A.D", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                        {
                                            // RICHIAMO E APRO IL FORMQ E CHIEDO QUANTO HO ORDINATO
                                            formQuestion = new FormQ($"ins. G.A.D per {(string)riga.Cells["Prodotto"].Value}:"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                                            formQuestion.tBinput.Text = "";
                                            formQuestion.Text = $"G.A.D";
                                            formQuestion.tBinput.MaxLength = 70;
                                            if (formQuestion.ShowDialog() == DialogResult.OK)
                                            {
                                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                                //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                                {
                                                    MessageBox.Show("Devi scrivere qualcosa per poter continuare", "ins. G.A.D", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                                }
                                                else
                                                // LEGGO VALORE INSERITO
                                                {
                                                    string ins = formQuestion.tBinput.Text;

                                                    // RIPORTO RISULATO IN OUTPUT
                                                    Console.WriteLine($"Letto: {ins}");


                                                    // FACCIO CHIAMATA UPDATE
                                                    string queryUpGAD = $"UPDATE [dbo].[magazzino] SET UltimoGAD = @gad WHERE (id = @pos);";
                                                    using (SqlCommand UpGad = new SqlCommand(queryUpGAD, connection))
                                                    {
                                                        // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                                        UpGad.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                                        UpGad.Parameters.AddWithValue("@gad", ins);

                                                        // PROVA CORRETTA ESECUZIONE
                                                        try
                                                        {
                                                            UpGad.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                            MessageBox.Show("G.A.D inserito", "Inserimento", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                                        }
                                                        // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                                        catch (Exception ex) { MessageBox.Show($"Errore G.A.D: {ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Nessun G.A.D inserito", "Movimento annullato", MessageBoxButtons.OK, MessageBoxIcon.Information); // Sottraggo 0
                                        }
                                        // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:

                                        // Passo oggetto & quantità
                                        auth.WrtLog((string)riga.Cells["Prodotto"].Value, RisDecimal, "N. Ordine");
                                        // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                        Console.WriteLine("aggiornando Log ...");

                                        MessageBox.Show("Inserimento Ordine Effettuato", "Riuscito", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                    }
                                    // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                    catch (Exception ex) { MessageBox.Show($"Errore Quantità Ordine: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                                    OggettiM();
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Nessun valore inserito: quantità 0", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // Sottraggo 0
                        }
                    }
                }

            }
            catch (Exception eX)
            {
                MessageBox.Show($"Hey, qualcosa è andato storto:\n{eX}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void ComboBox()
        {
            cBunitàMisura.Items.Clear();
            cBunitàMisura.Text = "";

            // LISTA DI VALORI CHE DOVRANNO ESSERE SCELTI
            string[] installs = new string[] { "kg", "g", "mg", "t", "L", "mL" };

            // INSERISCO I VALORI DELLA LISTA DENTRO cBunitàMisura PER POI POTERGLI SCEGLIERE
            cBunitàMisura.Items.AddRange(installs);
            this.Controls.Add(this.cBunitàMisura);
        }
        // TAB PER EXCEL
        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (ExcelTopen == null || ExcelTopen.IsDisposed)
            {
                // Per Aprire schermata 'RiOrdino.cs'
                ExcelTopen = new Pages.excelTab();

                ExcelTopen.Show(); // Aprirlo
            }
            else
                ExcelTopen.BringToFront();
        }
        private void btnCexcel_Click(object sender, EventArgs e)
        {
            if (ExcelTopen == null || ExcelTopen.IsDisposed)
            {
                // Per Aprire schermata 'RiOrdino.cs'
                ExcelTopen = new Pages.excelTab();

                ExcelTopen.Show(); // Aprirlo
            }
            else
                ExcelTopen.BringToFront();
        }

        #region :AddOn

        // AGGIUNTE DELLA VERSIONE 1.2.0
        private void btnChangeMail_Click(object sender, EventArgs e)
        {
            // NEW BUTTON ⇓⇓⇓
        }
        private void btnCmail_Click(object sender, EventArgs e)
        {
            using (var connett = auth.dbCall())
            {
                DataGridViewRow riga = dGvDataBase.CurrentRow; // LEGGO LA CELLA SELEZIONATA
                int attruolo = (int)riga.Cells["ruolo"].Value;

                if (attruolo >= 2)
                {
                    MessageBox.Show($"Non puoi cambiare questo campo,\nper l' utente: {(string)riga.Cells["usr"].Value}", "Impossibile", MessageBoxButtons.OK);
                    // QUESTI RUOLI NON HANNO MAIL
                }
                else
                {
                    // INIZIO CAMBIAMENTO RUOLO
                    if (MessageBox.Show($"Vuoi modificare la mail corrispondente a:\n • {(string)riga.Cells["usr"].Value}", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // creo variabile che mi risponde solo true o false
                        bool avanza = false;
                        while (avanza == false) // 'avanzata' mi permette di uscire dal ciclo while
                        {
                            // RICHIAMO E APRO IL FORMQ
                            formQuestion = new FormQ($"Assegna nuova mail per {(string)riga.Cells["usr"].Value}"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi

                            formQuestion.tBinput.Text = "";
                            formQuestion.Text = "Cambio e-mail";
                            formQuestion.tBinput.MaxLength = 70;
                            if (formQuestion.ShowDialog() == DialogResult.OK)
                            {
                                if (formQuestion.tBinput.Text == "")
                                {
                                    avanza = false;
                                    // RICHIEDI FINCHE NON INSERISCE QUALCOSA
                                }
                                else
                                {
                                    string lettoMail = formQuestion.tBinput.Text;

                                    // Verifico la connessione al database
                                    Console.WriteLine("Stato connessione: " + connett.State);
                                    if (connett.State == ConnectionState.Closed)
                                        connett.Open();

                                    string update = "update dbo.listuser SET email = @M WHERE (id_user = @id);";
                                    using (SqlCommand cmd = new SqlCommand(update, connett))
                                    {
                                        // VALUES(@M, @id)
                                        cmd.Parameters.AddWithValue("@M", lettoMail); // update mail
                                        cmd.Parameters.AddWithValue("@id", (int)riga.Cells["id_user"].Value);
                                        try
                                        {
                                            cmd.ExecuteNonQuery();

                                            MessageBox.Show("Modifica della mail effettuata", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                        catch (Exception ex)
                                        {
                                            MessageBox.Show($"Errore durante la modifica:\n{ex.Message}", "Errore cambiamento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        }
                                        avanza = true; // Avanza
                                        dTuser(); // AGGIORNO dataGrid
                                    }
                                }
                            }
                            else
                            {
                                avanza = true; // annulla
                                // L'UTENTE HA PREMUTO 'x' --> SUPPONIAMO VOGLIA USCIRE SENZA EFFETTUARE NESSUNA MODIFICA
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Hai selezionato di no!\nLa mail non verrà modificato", "Annullato", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            // NEW BUTTON ⇓⇓⇓
        }
        private void btnCrole_Click(object sender, EventArgs e)
        {
            using (var connett = auth.dbCall())
            {
                DataGridViewRow riga = dGvDataBase.CurrentRow; // LEGGO LA CELLA SELEZIONATA

                int ruoloCambio;
                int attruolo = (int)riga.Cells["ruolo"].Value;

                if (attruolo >= 2)
                {
                    MessageBox.Show($"Non puoi cambiare ruolo a questo utente:\n •  {(string)riga.Cells["usr"].Value}", "Impossibile",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // RUOLO MASSIMO CAMBIABILE == 1
                }
                else
                {
                    // IMPOSSIBILE AUTO-MODIFICARSI
                    if ((string)riga.Cells["usr"].Value == auth.Variabili.USR)
                        MessageBox.Show($"Non puoi cambiarti il ruolo da solo", "Impossibile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else
                    {
                        // INIZIO CAMBIAMENTO RUOLO
                        if (MessageBox.Show($"Vuoi modificare i permessi di:\n • {(string)riga.Cells["usr"].Value}", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            // creo variabile che mi risponde solo true o false
                            bool avanza = false;
                            while (avanza == false) // 'avanzata' mi permette di uscire dal ciclo while
                            {
                                // RICHIAMO E APRO IL FORMQ
                                formQuestion = new FormQ($"Assegna nuovo ruolo a {(string)riga.Cells["usr"].Value}\n(ruoli disponibili: 0 - 1)"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi

                                formQuestion.tBinput.Text = "";
                                formQuestion.Text = "Upgrade/Downgrade n. Ruolo";
                                formQuestion.tBinput.MaxLength = 70;
                                if (formQuestion.ShowDialog() == DialogResult.OK)
                                {
                                    if (formQuestion.tBinput.Text == "")
                                    {
                                        avanza = false;
                                        // RICHIEDI FINCHE NON INSERISCE QUALCOSA
                                    }
                                    else
                                    {
                                        int lettoN = Convert.ToInt32(formQuestion.tBinput.Text);
                                        if (lettoN >= 2)
                                        {
                                            MessageBox.Show("Inserisci un ruolo equivalente a:\n •  0\n •  1", "Ruolo non valido", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                            avanza = false;
                                        }
                                        else
                                        {
                                            // Verifico la connessione al database
                                            Console.WriteLine("Stato connessione: " + connett.State);
                                            if (connett.State == ConnectionState.Closed)
                                                connett.Open();

                                            ruoloCambio = Convert.ToInt32(formQuestion.tBinput.Text); // Sostituisci con quello che c'è scritto

                                            string update = "update dbo.listuser SET ruolo = @role WHERE (id_user = @id);";
                                            using (SqlCommand cmd = new SqlCommand(update, connett))
                                            {
                                                // VALUES(@role, @id)
                                                cmd.Parameters.Add("@role", SqlDbType.Int).Value = ruoloCambio; // Nuovo ruolo
                                                cmd.Parameters.AddWithValue("@id", (int)riga.Cells["id_user"].Value);
                                                try
                                                {
                                                    cmd.ExecuteNonQuery();

                                                    MessageBox.Show("Modifica ruolo effettuata", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                                    // PlaceHolder dei txtBox
                                                    auth.PlaceHolder(tbUser, "ins username");
                                                    auth.PlaceHolder(tbNominativo, "ins email");
                                                    auth.PswPlaceHolder(tbPassword, "ins password");
                                                }
                                                catch (Exception ex)
                                                { MessageBox.Show($"Errore durante la modifica:\n{ex.Message}", "Errore cambiamento", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                                            }
                                            avanza = true; // Avanza
                                            dTuser(); // AGGIORNO dataGrid
                                        }
                                    }
                                }
                                else
                                {
                                    // UTENTE HA PREMUTO SULLA 'x'
                                    // PRESUMIAMO NON VOGLIA PIù CAMBIARE RUOLO E QUINDI USCIAMO
                                    avanza = true; // procedi
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Hai selezionato di no!\nIl ruolo non verrà modificato", "Annullato", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }
        #endregion

        #region :ModificheCelle

        // LEGGO CELLA
        private void dGvProdotti_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            // QUI LEGGO IL VECCHIO VALORE PRENSENTE NELLA CELLA

            DataGridViewCell cells = dGvProdotti.CurrentCell;

            string OLDs = cells.Value.ToString();

            valoreLetto = OLDs; // SALVO IN UNA VARIABILE COSì CHE POSSA SAPERE IL VALORE CHE AVEVO
        }

        // Event x MODIFICARE VALORE DATABASE NUOVA CELLA
        private void dGvProdotti_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // LEGGO NUOVA CELLA
            DataGridViewCell cells = dGvProdotti.CurrentCell;

            string NewsV = cells.Value.ToString(); // CIò CHE HO CAMBIATO
            
            // LA RIGA CHE è STATA MODIFICATA
            DataGridViewRow row = dGvProdotti.Rows[e.RowIndex];

            if (valoreLetto == NewsV)
                return; // SE NON EFFETTUO CAMBIAMENTI (ciò che c'è scritto rimane invariato) NON FACCIO NULLA
            else
            {
                // SE INVECE è CAMBIATO QUALCOSA,
                
                // CHIEDO SE è SE SI VUOLE VERAMENTE MODIFICARE
                if (MessageBox.Show($"Hai Cambiato la Cella:\n  • da {valoreLetto}\n → a {NewsV}\n\nConfermi la Modifica?",
                            "Conferma richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                // RICHIEDO LA CONFERMA, SE LA RISPOSTA DEL DIALOGO E' 'Sì' ALLORA:
                {
                    try
                    {
                        // PROVO A MODFICARE

                        if (e.RowIndex < 0) // EVITARE ERRORI
                                            // SE MODIFICO GLI HEADER (-1) == IMPOSSIBILE
                            return;

                        // VALORI
                        int id = Convert.ToInt32(row.Cells["id"].Value); // VALORE DEL TITOLO LETTO NELLA TABELLA
                        string Colonna = dGvProdotti.Columns[e.ColumnIndex].Name; // PRENDO L'HEADER DELLA COLONNA
                        object nuovoValore = row.Cells[e.ColumnIndex].Value;

                        using (var connect = auth.dbCall()) // Mi connetto al Db
                        {
                            if (connect.State == ConnectionState.Closed)
                                connect.Open();

                            // CHIAMATA query AL DB
                            //modifica [dbo].[magazzino] e imposta il la colonna X con il valore cambiato DOVE l'id corrisponde a quello letto
                            string query = $"UPDATE dbo.magazzino SET [{Colonna}] = @val where id = @id";
                            using (SqlCommand cmd = new SqlCommand(query, connect))
                            {
                                cmd.Parameters.AddWithValue("@val", nuovoValore ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@id", id);

                                // ESEGUO
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (Exception ex) { MessageBox.Show($"Errore:\n{ex}"); }
                }
                else
                {
                    // AGGIORNO LA DATAGRID PER RIPORTARE COM'ERA PRIMA
                    OggettiM();
                }
            }
        }
        #endregion

    }
}