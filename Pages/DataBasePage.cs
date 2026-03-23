// using Microsoft.Data.SqlClient; → Conflitto con System.Data.SqlClint
// using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Presentation;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MagazzinoCode.Pages
{
    public partial class DataBasePage : Form
    {
        #region :Variabili
        private DataTable dtMagazzino = new DataTable(); // tabelle del Magazzino

        // Variabile 'formQuestion' per RICHIAMARE Ed APRIRE IL FORMQ
        FormQ formQuestion;

        // Variabili 'decimal' per lettura dati della dT
        private decimal RisultatoDEP = new decimal(); // Risultato del Deposito
        private decimal RisultatoPrel = new decimal(); // Risultato Prelievo
        private decimal RisultatoORD = new decimal(); // Risultato Ordine
        private decimal RisultatoDepORD = new decimal(); // Risultato Deposito Ordine

        //SqlCommand SQLcommand { get; set; }

        // Variabile statica per memorizzare istanza pagine
        private static Pages.SuperUserPage SuserPageOpen = null;
        #endregion
        public DataBasePage()
        {
            InitializeComponent();

            // VALORI DEL WinForm
            FormBorderStyle = FormBorderStyle.FixedDialog;
            //WindowState = FormWindowState.;
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterScreen;
            this.MaximumSize = new Size(1280, 800);
            this.MaximizeBox = false; // TOLGO POSSOBILITà DI METTERE A SCHERMO INTERO L'APP
            this.ClientSize = new Size(1168, 760);

            // BTN di LogOut
            btnLogout.Visible = false;
            lblVersione.Visible = false;
            btnModeColor.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnModeColor.FlatAppearance.MouseDownBackColor = Color.Transparent;

            // Carico la DataGrid
            dataGridOggetti();
            auth.LogLoad(dGvCron);

            #region :btn>SuperUser

            // Se il mio utente ha ruolo "1"
            if (auth.Variabili.Role == "1" || auth.Variabili.Role == "2")
                // Allora potrà vedere il bottone
                btnSuperUser.Visible = true;
            else
                btnSuperUser.Visible = false;
            #endregion

            // DEVO TOGLIERE I VECCHI BOTTONI
            btnConArrivo.Visible = false;
            btnPrelievo.Visible = false;
            btnDeposito.Visible = false;
            btnRiordino.Visible = false;
        }

        #region :DataGrid
        #region :Colori

        // CREO void CHE MI DICE A CHE TABELLE EFFETTUARE IL CAMBIO DEI COLORI
        // lo utilizzo in dVgLog (Cronologia Movimenti)
        private void DGVLog_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) => ControllaQuantitàECambioColore(dGvCron);
        // sia in dGvMagazzino, dove visualizzo i miei prodotti
        private void DGVMagazzino_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e) => ControllaQuantitàECambioColore(dGvMagazzino);

        // funzione CAMBIO COLORI:
        private void ControllaQuantitàECambioColore(DataGridView tabella)
        {   // se la tabella corrisponde a quella dei Prodotti
            if (tabella == dGvMagazzino)
            {
                // Connessione al database
                using (var connection = auth.dbCall())
                {
                    if (connection.State == ConnectionState.Closed)
                        connection.Open(); // Apro la connessione se era chiusa
                    Console.WriteLine($"Stato connesione {connection.State}"); // Mostro stato

                    SqlCommand delete = new SqlCommand("Truncate table [dbo].[riordino];", connection);
                    delete.ExecuteNonQuery();

                    try
                    { // QUINDI PROVA:

                        // VERIFICARE se c'è qualcosa da RIORDINARE
                        foreach (DataGridViewRow riga in dGvMagazzino.Rows)
                        {
                            // Preleva i valori delle celle
                            decimal quantita = Convert.ToDecimal(riga.Cells["Quantità"].Value ?? 0);
                            decimal limite = Convert.ToDecimal(riga.Cells["LimiteRiordino"].Value ?? 0);
                            decimal carico = Convert.ToDecimal(riga.Cells["Ordinato"].Value ?? 0);

                            // Se la quantità è inferiore o uguale al limite e non ci sono carichi, colora la riga
                            if (quantita <= limite && carico == 0)
                            {
                                // ALLORA COLORAMI LA RIGA PER FARMELO PRESENTE
                                riga.DefaultCellStyle.BackColor = Color.LightCoral;

                                // Ed inserisci l'oggetto nella tabella di riordino
                                string inQuery = "INSERT INTO [dbo].[riordino] ([Prodotto], [Codice], [Fornitore], [CodFornitore]) VALUES (@Pr, @Cd, @F, @Cf)";
                                using (SqlCommand cmd = new SqlCommand(inQuery, connection))
                                {
                                    // Aggiunge i parametri per evitare SQL Injection
                                    cmd.Parameters.AddWithValue("@Pr", riga.Cells["Prodotto"].Value?.ToString() ?? string.Empty);
                                    cmd.Parameters.AddWithValue("@Cd", riga.Cells["Codice"].Value?.ToString() ?? string.Empty);
                                    cmd.Parameters.AddWithValue("@F", riga.Cells["Fornitore"].Value?.ToString() ?? string.Empty);
                                    cmd.Parameters.AddWithValue("@Cf", riga.Cells["CodFornitore"].Value?.ToString() ?? string.Empty);

                                    try
                                    {
                                        cmd.ExecuteNonQuery();  // Esegue la query di inserimento

                                        // Ora devo aggiornare la mia DataGrid
                                        auth.DtRiordino();
                                    }
                                    // Se non è possibile fare ciò mostrami perché
                                    catch (Exception eXe)
                                    {
                                        MessageBox.Show($"Errore inserimento:\n{eXe}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }
                                }
                            }
                            else if (carico > 0)
                            {
                                // SE NELLA CASELLA DI ORDINI è PRESENTE QUALCOSA ALLORA FACCIO VEDERE CHE QUELL' OGGETTO HA QUALCOSA IN ORDINE
                                riga.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow; // CON COLORE GIALLO
                            }
                            else
                            {   // SE TUTTO APPOSTO SETTA COLORE DEAFULT
                                riga.DefaultCellStyle.BackColor = Color.White;  // Colore di default se non sono necessari riordini

                            }
                        }
                        // Dimmi se c'è qualche riga nel mio database
                        Console.WriteLine($"Sono presenti {auth.Variabili.DtOrdini.Rows.Count} righe nel database Riordino");

                        if (auth.Variabili.DtOrdini.Rows.Count > 0)
                        {
                            btnRiordino.Text = "Sono presenti oggetti da ordinare";
                            bCOpenOrdini.Testo = "Sono presenti oggetti da ordinare";

                            btnRiordino.ForeColor = Color.Red; // testo rosso
                            bCOpenOrdini.ColoreTesto = Color.FloralWhite; // testo rosso
                            // button utilizzabile
                            btnRiordino.Enabled = false;
                            bCOpenOrdini.Enabled = true;
                        }
                        else
                        {
                            // Niente? allora non rendo utilizzabile il btn
                            btnRiordino.Text = "Non sono presenti oggetti da ordinare";
                            bCOpenOrdini.Testo = "Non sono presenti oggetti da ordinare";

                            btnRiordino.ForeColor = Color.Black;
                            bCOpenOrdini.ColoreTesto = Color.Black;

                            btnRiordino.Enabled = false;
                            bCOpenOrdini.Enabled = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Errore:\n{ex}", "Problema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally // IN FINE
                    {
                        // Chiude la connessione se è ancora aperta
                        if (connection.State == ConnectionState.Open)
                            connection.Close();
                    }
                }
            }
            // TABELLA == (Cronologia Movimenti)
            else if (tabella == dGvCron)
            {
                // Gestione del colore delle righe nella DataGridView di cronologia
                foreach (DataGridViewRow riga in dGvCron.Rows)
                {
                    // LEGGI LA COLONNA DELL' OPERAZIONE
                    string operazione = riga.Cells["Operazione"].Value?.ToString();

                    switch (operazione) // IN BASE A COSA LEGGO
                    {
                        // SE "Nuovo Oggetto"
                        case "Nuovo Oggetto":
                            riga.DefaultCellStyle.BackColor = Color.LightBlue;
                            break;
                        // SE
                        case "Canc. Oggetto":
                            riga.DefaultCellStyle.BackColor = Color.Red;
                            riga.DefaultCellStyle.ForeColor = Color.White;
                            break;

                        case "Prelievo Q.":
                            riga.DefaultCellStyle.BackColor = Color.Orange;
                            break;

                        case "Deposito Q.":
                            riga.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                            break;

                        case "N. Ordine":
                            riga.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;

                        // ordine su un oggetto che aveva già qualcosa di ordinato
                        case "Ordine Aggiuntivo":
                            riga.DefaultCellStyle.BackColor = Color.Green;
                            break;
                        // PREVEDO IL COLORE DI BASE
                        default:
                            riga.DefaultCellStyle.BackColor = Color.White;  // Colore di default per le righe non specifiche
                            break;
                    }
                }
            }
        }
        #endregion :Colori

        private void dataGridOggetti()
        {
            auth.DtMag(dGvMagazzino);

            // Non mostro né "id" né "LimiteRiordino"
            dGvMagazzino.Columns["id"].Visible = false; // .Columns mi permette di prendere una colonna della mia chiamata al DataBase e decidere se vederla o no
            dGvMagazzino.Columns["LimiteRiordino"].Visible = false;
            dGvMagazzino.Columns["CodFornitore"].Visible = false; // NON MOSTRO I DUE CODICI DEL FORNITORE NELLA TABELLA BASE DI TUTTI GLI UTENTI
            dGvMagazzino.Columns["Fornitore"].Visible = false;

            dGvMagazzino.Columns["UltimoGAD"].HeaderText = "Ultimo G.A.D";

            dGvMagazzino.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Mi mostra tutto 'schiacciato nella tabella' senza dover usare scroll bar

            dGvMagazzino.RowHeadersVisible = false; // rimuove la tabella a Sx con freccietta che permette di selezionare tutta la riga

            dtMagazzino = auth.Variabili.DtMagazzino; // salva la DataTable nella variabile globale
        }
        #endregion

        private void btnSuperUser_Click(object sender, EventArgs e)
        {
            // VERIFICO SE PAGINA GIà PRESENTE
            if (SuserPageOpen == null || SuserPageOpen.IsDisposed)
            {
                // NON è PRESENTE? ➡️ ALLORA CREALA
                SuserPageOpen = new Pages.SuperUserPage();
                SuserPageOpen.Show();
            }
            else
            {
                // SE PRESENTE PORTALA IN PRIMO PIANO
                SuserPageOpen.BringToFront(); // metodo che sposta la finestra già aperta in primo piano.
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Chiusura completa dell'applicazione
            Application.Exit();
        }

        #region Searching
        private void tBprodotto_TextChanged_1(object sender, EventArgs e)
        {
            // Disabilita temporaneamente la ricerca su altri campi, se necessario sostituisci il testo
            tBcodice.Enabled = false;
            tBposizione.Enabled = false;
            tBgad.Enabled = false;
            tBcodice.Text = "";
            tBposizione.Text = "";
            tBgad.Text = "";

            // Filtro ricerca nella collonna Prodotto
            dtMagazzino.DefaultView.RowFilter = "Prodotto LIKE '%" + tBprodotto.Text + "%'";

            // If tbProdotto == empty turn on all the txtBox
            if (tBprodotto.Text == "")
            {
                tBcodice.Enabled = true;
                tBposizione.Enabled = true;
                tBgad.Enabled = true;
            }
        }

        private void tBposizione_TextChanged_1(object sender, EventArgs e)
        {
            // Disabilita temporaneamente la ricerca su altri campi, se necessario sostituisci il testo
            tBcodice.Enabled = false;
            tBprodotto.Enabled = false;
            tBgad.Enabled = false;
            tBcodice.Text = "";
            tBprodotto.Text = "";
            tBgad.Text = "";

            // Filtro ricerca nella collonna Posizione
            dtMagazzino.DefaultView.RowFilter = "Posizione LIKE '%" + tBposizione.Text + "%'";

            // If tbPosizione == empty turn on all the txtBox
            if (tBposizione.Text == "")
            {
                tBcodice.Enabled = true;
                tBprodotto.Enabled = true;
                tBgad.Enabled = true;
            }
        }

        private void tBcodice_TextChanged_1(object sender, EventArgs e)
        {
            // Disabilita temporaneamente la ricerca su altri campi, se necessario sostituisci il testo
            tBprodotto.Enabled = false;
            tBposizione.Enabled = false;
            tBgad.Enabled = false;
            tBprodotto.Text = "";
            tBposizione.Text = "";
            tBgad.Text = "";

            // Filtro ricerca nella collonna Codice
            dtMagazzino.DefaultView.RowFilter = "Codice LIKE '%" + tBcodice.Text + "%'";

            // If tbCodice == empty turn on all the txtBox
            if (tBcodice.Text == "")
            {
                tBprodotto.Enabled = true;
                tBposizione.Enabled = true;
                tBgad.Enabled = true;
            }
        }

        // NUOVO TextBox di RICERCA per 'Ultimo G.A.D'
        private void tBgad_TextChanged(object sender, EventArgs e)
        {
            // Disabilita temporaneamente la ricerca su altri campi, se necessario sostituisci il testo
            tBprodotto.Enabled = false;
            tBposizione.Enabled = false;
            tBcodice.Enabled = false;
            tBprodotto.Text = "";
            tBposizione.Text = "";
            tBcodice.Text = "";

            // Filtro ricerca nella collonna G.A.D
            dtMagazzino.DefaultView.RowFilter = "UltimoGAD LIKE '%" + tBgad.Text + "%'";

            // If tbGad == empty turn on all the txtBox
            if (tBgad.Text == "")
            {
                tBprodotto.Enabled = true;
                tBposizione.Enabled = true;
                tBcodice.Enabled = true;
            }
        }
        #endregion

        #region :CambioQuantityOlds

        // BOTTONE DI PRELIEVO OGGETTI
        private void btnPrelievo_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = auth.dbCall()) // EFFETTUARE CONNESSIONE
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    // Faccio Focus sulla riga da me selezionata
                    DataGridViewRow riga = dGvMagazzino.CurrentRow;
                    decimal oldVal = (decimal)riga.Cells["Quantità"].Value;

                    // PRENDO INFO ORA
                    string DataOdierna = DateTime.Now.ToString();
                    Console.WriteLine(DataOdierna);


                    // INIZIO AZIONE DI PRELIEVO
                    if (MessageBox.Show($"Vuoi Prelevare n. di • {(string)riga.Cells["Prodotto"].Value} •\ndall' archivio?\nConfermi?",
                        "Conferma prelievo richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // creo variabile che mi risponde solo true o false
                        bool avanza = false;
                        decimal NewVal = new decimal();

                        while (avanza == false)
                        {
                            // RICHIAMO E APRO IL FORMQ
                            formQuestion = new FormQ($"Valore di {(string)riga.Cells["Prodotto"].Value} da prelevare"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                            formQuestion.tBinput.Text = "";
                            // MOSTRO OGGETTO SU CUI SI STA FAVENDO OPERAZIONE
                            formQuestion.Text = $"Oggetto Selezionato: {(string)riga.Cells["Prodotto"].Value}";
                            formQuestion.tBinput.MaxLength = 70;
                            if (formQuestion.ShowDialog() == DialogResult.OK)
                            // PRENDO VALORE E:
                            {
                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                {
                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                    avanza = false; // Non avanzare
                                }
                                else
                                // LEGGO VALORE INSERITO
                                {
                                    string quantità = formQuestion.tBinput.Text;
                                    NewVal = Convert.ToDecimal(quantità); // Sostituisci con quello che c'è scritto

                                    if (NewVal > oldVal)
                                    {
                                        MessageBox.Show($"Impossibile prelevare {NewVal}{(string)riga.Cells["Misura"].Value} di {(string)riga.Cells["Prodotto"].Value}" +
                                            $"\nvalore più alto di quello presente nel magazzino", "Impossibile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        avanza = false;
                                    }
                                    else // CALCOLO LA SOTTRAZIONE DA AGGIORNARE IN UPDATE
                                    {
                                        RisultatoPrel = oldVal - NewVal;

                                        // RIPORTO RISULATO IN OUTPUT
                                        Console.WriteLine($"Risultato sottrazione: {RisultatoPrel}");


                                        // FACCIO CHIAMATA UPDATE
                                        string queryUpdate = $"UPDATE dbo.magazzino SET  Quantità = @Up WHERE (id = @pos);";

                                        decimal RisDecimal = Convert.ToDecimal(RisultatoPrel);
                                        using (SqlCommand cmd = new SqlCommand(queryUpdate, connection))
                                        {
                                            // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                            cmd.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                            cmd.Parameters.Add("@Up", SqlDbType.Decimal).Value = RisultatoPrel;

                                            // PROVA CORRETTA ESECUZIONE
                                            try
                                            {
                                                cmd.ExecuteNonQuery();

                                                // 2️⃣ PRESENZA SCADENZA?
                                                if (MessageBox.Show($"{(string)riga.Cells["Prodotto"].Value} ha una data di scadenza?\nVuoi inserirla?",
                                                "ins. Scadenza", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                                {
                                                    string scadenza = Convert.ToString(riga.Cells["Scadenza"].Value);

                                                    if (!string.IsNullOrWhiteSpace(scadenza)) // 3️⃣ SI C'è GIà UNA SCADENZA
                                                    {
                                                        // 4️⃣ IL PRODOTTO VECCHIO 'è STATO FINITO'
                                                        if (MessageBox.Show($"Questo prodotto presenta già una data di scadenza\n\nVuoi sovrasciverla?",
                                                        "Sovrascrivi Scadenza", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)   // SUPPONIAMO CHE NON CI SONO PIù OGGETTI APERTI, QUESTO è NUOVO 
                                                        {
                                                            // RICHIAMO E APRO IL FORMQ
                                                            formQuestion = new FormQ($"Sovrascrivi la data di scadenza"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi

                                                            // MOSTRO OGGETTO SU CUI SI STA FAVENDO OPERAZIONE
                                                            formQuestion.Text = $"Inserimento Scadenza (yyyy-MM-dd)";
                                                            formQuestion.tBinput.MaxLength = 70;
                                                            if (formQuestion.ShowDialog() == DialogResult.OK)
                                                            {
                                                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0") && (formQuestion.tBinput.Text != "ins data scadenza (yyyy-MM-dd)"))
                                                                //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                                                {
                                                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                                                    avanza = false;
                                                                }
                                                                else
                                                                {
                                                                    // LEGGO COSA è STATO INSERITO
                                                                    string dataup = formQuestion.tBinput.Text;

                                                                    // CHIAMATA AL MySQL PER TABELLA tb_magazzino DOVE AGGIORNO LA DATA
                                                                    string dtasql = "UPDATE [C:\\SQLDATABASE\\DB_MAGTEST.MDF].dbo.magazzino SET Scadenza = @scadup WHERE (id = @posup);";
                                                                    using (SqlCommand cmddateu = new SqlCommand(dtasql, connection))
                                                                    {
                                                                        // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                                                        cmddateu.Parameters.AddWithValue("@posup", (int)riga.Cells["id"].Value);
                                                                        cmddateu.Parameters.Add("@scadup", SqlDbType.Date).Value = dataup;

                                                                        // PROVA CORRETTA ESECUZIONE
                                                                        try
                                                                        {
                                                                            cmddateu.ExecuteNonQuery();

                                                                            MessageBox.Show("Data scadenza sovrascitta", "ins scadenza", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                                                        }
                                                                        // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                                                        catch (Exception ex)
                                                                        {
                                                                            MessageBox.Show($"Errore sovrascrizione data di scadenza:\n{ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                                            avanza = true;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            else
                                                            {
                                                                MessageBox.Show("Nessun scadenza inserita", "Annullato!", MessageBoxButtons.OK, MessageBoxIcon.Stop); // AGGIUNGI NULLA
                                                            }
                                                        }
                                                        else
                                                        {
                                                            MessageBox.Show("Data di scadenza non aggiornata", "Scadenza", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                                            // SUPPONIAMO QUINDI CHE VADA A CERCARE IL PRODOTTO GIà UTILIZZATO E CHE LO FINISCA
                                                        }
                                                    }
                                                    else    // NON ESISTE SCADENZA GIà INSERITA IN PRESENZA
                                                    {
                                                        // RICHIAMO E APRO IL FORMQ
                                                        formQuestion = new FormQ($"Inserisci data di scadenza"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi

                                                        // MOSTRO OGGETTO SU CUI SI STA FAVENDO OPERAZIONE
                                                        formQuestion.Text = $"Inserimento Scadenza (yyyy-MM-dd)";
                                                        formQuestion.tBinput.MaxLength = 70;
                                                        if (formQuestion.ShowDialog() == DialogResult.OK)
                                                        {
                                                            if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0") && (formQuestion.tBinput.Text != "ins data scadenza (yyyy-MM-dd)"))
                                                            //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                                            {
                                                                MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                                                avanza = false;                                                            
                                                            }
                                                            else
                                                            {
                                                                // LEGGO COSA è STATO INSERITO
                                                                string datains = formQuestion.tBinput.Text;

                                                                // CHIAMATA AL MySQL PER TABELLA tb_magazzino DOVE AGGIORNO LA DATA
                                                                string dtains = "UPDATE dbo.magazzino SET Scadenza = @scadins WHERE (id = @posins);";
                                                                using (SqlCommand cmddateins = new SqlCommand(dtains, connection))
                                                                {
                                                                    // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                                                    cmddateins.Parameters.AddWithValue("@posins", (int)riga.Cells["id"].Value);
                                                                    cmddateins.Parameters.AddWithValue("@scadins", datains);

                                                                    // PROVA CORRETTA ESECUZIONE
                                                                    try
                                                                    {
                                                                        cmddateins.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                                        MessageBox.Show("Data scadenza inserita", "ins scadenza", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                                                    }
                                                                    // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                                                    catch (Exception ex)
                                                                    {
                                                                        MessageBox.Show($"Errore inserimento data di scadenza:\n{ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                                        avanza = true;
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            MessageBox.Show("Nessun scadenza inserita", "Annullato!", MessageBoxButtons.OK, MessageBoxIcon.Stop); // AGGIUNGI NULLA
                                                        }
                                                    }
                                                }
                                                else // NO NESSUNA SCADENZA
                                                {
                                                    MessageBox.Show("Nessuna data di scadenza inserista", "Scadenza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                                }

                                                // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:

                                                // Passo oggetto & quantità
                                                auth.WrtLog((string)riga.Cells["Prodotto"].Value, NewVal, "Prelievo Q.");
                                                // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                                Console.WriteLine("aggiornando Log ...");

                                                MessageBox.Show("Prelievo riuscito", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                            }
                                            // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                            catch (Exception ex) { MessageBox.Show($"Errore Prelevato Finale: {ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error); }

                                            avanza = true; // & Avanza
                                        }
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nessun valore inserito: prelevato 0", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); // Sottraggo 0

                                /* avanza = false; // avanza */
                                break;
                            }
                        }
                    }
                    // L'UTENTE NON VUOLE FARE NESSUN PRELIEVO
                    else { MessageBox.Show("Hai selezionato 'No'\nNon verrà Prelevato niente.", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); }

                    // AGGIORNO LE MIE TABELLE.
                    auth.LogLoad(dGvCron);
                    auth.DtMag(dGvMagazzino);
                }
            }

            // QUALUNQUE Errore non mi farà Continuare
            catch (Exception eX)
            {
                MessageBox.Show($"Errore:\n{eX}\nnel prelievo", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // BUTTON DI DEPOSITO
        private void btnDeposito_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (var connection = auth.dbCall())
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    // Faccio Focusa sulla riga da me selezionata
                    DataGridViewRow riga = dGvMagazzino.CurrentRow;
                    decimal oldV = (decimal)riga.Cells["Quantità"].Value; // PRENDO VALORE ATTUALE DI QUANTITA'

                    if (MessageBox.Show($"Vuoi Depositare n. di • {(string)riga.Cells["Prodotto"].Value} • nell archivio?\nConfermi?",
                        "Conferma deposito richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // creo variabile che mi risponde solo true o false
                        bool avanza = false;
                        decimal NewV = new decimal();

                        while (avanza == false)
                        {
                            // RICHIAMO E APRO IL FORMQ
                            formQuestion = new FormQ($"Valore di {(string)riga.Cells["Prodotto"].Value} da depositare"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                            formQuestion.tBinput.Text = "";
                            // MOSTRO OGGETTO AL QUALE SI STA OPERANDO
                            formQuestion.Text = $"Oggetto Selezionato: {(string)riga.Cells["Prodotto"].Value}";
                            formQuestion.tBinput.MaxLength = 70;
                            if (formQuestion.ShowDialog() == DialogResult.OK)
                            // PRENDO VALORE E:
                            {
                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                {
                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    avanza = false; // Non avanzare
                                }
                                else
                                // LEGGO VALORE INSERITO
                                {
                                    string quantità = formQuestion.tBinput.Text;
                                    NewV = Convert.ToDecimal(quantità); // Sostituisci con quello che c'è scritto

                                    // CALCOLO LA SOMMA AGGIUNTA DA AGGIORNARE IN UPDATE
                                    RisultatoDEP = oldV + NewV;

                                    // FACCIO CHIAMATA UPDATE
                                    string queryUpdate = $"UPDATE dbo.magazzino SET Quantità = @Up WHERE (id = @pos);";

                                    decimal RisDecimal = Convert.ToDecimal(RisultatoDEP); // CONVERTO VALORE PER CORRETTO INSERIMENTO
                                    // il valore Quantità nel MySQL equivale a un DECIMAL()

                                    using (SqlCommand cmd = new SqlCommand(queryUpdate, connection))
                                    {
                                        // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                        cmd.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                        cmd.Parameters.Add("@Up", SqlDbType.Decimal).Value = RisultatoDEP;

                                        // PROVA CORRETTA ESECUZIONE
                                        try
                                        {
                                            cmd.ExecuteNonQuery(); // Esegui il comando UPDATE

                                            // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:

                                            // Passo oggetto & quantità
                                            auth.WrtLog((string)riga.Cells["Prodotto"].Value, NewV, "Deposito Q.");
                                            // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                            Console.WriteLine("aggiornando Log ...");

                                            MessageBox.Show("Deposito riuscito", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                        }
                                        // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                        catch (Exception ex) { MessageBox.Show($"Errore Deposito Finale: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); }

                                        avanza = true; // & Avanza
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nessun valore inserito: depositato 0", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); // Sottraggo 0

                                /* avanza = false; // avanza */
                                break;
                            }
                        }
                    }
                    // L'UTENTE NON VUOLE FARE UN DEPOSITO
                    else { MessageBox.Show("Hai selezionato 'No'\nNon verrà Depositato niente.", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); }

                    // AGGIORNO LE MIE TABELLE.
                    auth.LogLoad(dGvCron);
                    auth.DtMag(dGvMagazzino);
                }
            }

            // QUALUNQUE Errore non mi farà Continuare
            catch (Exception eX)
            {
                MessageBox.Show($"Errore:\n{eX}\nnel depositare", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConArrivo_Click_1(object sender, EventArgs e)
        {   // CLICCO IL BOTTONE E PROVO A FARE:
            try
            {
                // Connessione al Database
                using (var connection = auth.dbCall())
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    // Faccio Focus sulla riga da me selezionata
                    DataGridViewRow riga = dGvMagazzino.CurrentRow;
                    // e leggo V. Quantità && V. Ordinato
                    decimal QuantityR = (decimal)riga.Cells["Quantità"].Value;
                    decimal Ord = (decimal)riga.Cells["Ordinato"].Value;

                    if (MessageBox.Show($"Vuoi Confermare l'arrivo e l'immagazzinamento\ndi • {(string)riga.Cells["Prodotto"].Value} • nell archivio?\nConfermi?",
                        "Conferma deposito richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // creo variabile che mi risponde solo true o false
                        bool avanza = false;
                        // & variabile per immagazzinare l'informazione che leggo dal TxT
                        decimal Arrivato = new decimal();

                        // inizio ciclo while
                        while (avanza == false) // 'avanzata' mi permette di uscire dal ciclo while
                        {
                            // RICHIAMO E APRO IL FORMQ PER INSERIMENTO VALORE
                            formQuestion = new FormQ($"{(string)riga.Cells["Prodotto"].Value} Ordinato da Depositare"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                            formQuestion.tBinput.Text = "";
                            // MOSTRO CHE OGGETTO HO SELEZIONATO
                            formQuestion.Text = $"Oggetto Selezionato: {(string)riga.Cells["Prodotto"].Value}";
                            formQuestion.tBinput.MaxLength = 70;
                            if (formQuestion.ShowDialog() == DialogResult.OK)
                            // PRENDO VALORE E:
                            {
                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                {
                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    avanza = false; // Non avanzare
                                }
                                else
                                // LEGGO VALORE INSERITO
                                {
                                    string quantitàArrivata = formQuestion.tBinput.Text;
                                    Arrivato = Convert.ToDecimal(quantitàArrivata); // Sostituisci con quello che c'è scritto

                                    // CALCOLO PER UPDATE
                                    RisultatoORD = Ord - Arrivato; // Ciò che sovrascrivo in Colonna 'Ordinato'
                                    RisultatoDepORD = QuantityR + Arrivato; // Ciò che sovrascrivo in Colonna 'Quantità'

                                    // SE IL RISULTATO DI 'RisultatoORD' risulta inferiore a 0
                                    if (RisultatoORD < 0)
                                    {
                                        // Questo vuol dire che ho inserito un valore più grande di quello che era stato ordinato
                                        MessageBox.Show("Valore confermato maggiore di quello che era Ordinato", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        // PER QUESTO MOTIVO TORNA INDIETRO
                                        avanza = false;
                                    }
                                    else
                                    // SE MAGGIORE O UGUALE A 0 HAI CONFERMATO CHE QUELLO CHE ERA ARRIVATO LO STAI DEPOSITANDO
                                    {
                                        // FACCIO CHIAMATA UPDATE

                                        // per Colonna 'Ordinato'
                                        string queryUpdateOr = $"UPDATE dbo.magazzino SET Ordinato = @UpOr WHERE (id = @pos);";
                                        // per Colonna 'Quantità'
                                        string queryUpdateQtà = $"UPDATE dbo.magazzino SET Quantità = @UpQ WHERE (id = @pos);";

                                        decimal RisOdecimal = Convert.ToDecimal(RisultatoORD); // CONVERTO VALORE PER CORRETTO INSERIMENTO
                                        decimal RisQdecimal = Convert.ToDecimal(RisultatoDepORD); // il valore Quantità nel MySQL equivale a un DECIMAL()

                                        // ESEGUO LA PRIMA CHIAMATA
                                        using (SqlCommand CmDxQ = new SqlCommand(queryUpdateQtà, connection))
                                        {
                                            // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                            CmDxQ.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                            CmDxQ.Parameters.Add("@UpQ", SqlDbType.Decimal).Value = RisQdecimal;

                                            // PROVA CORRETTA ESECUZIONE
                                            try
                                            {
                                                CmDxQ.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                Console.WriteLine("Quantità aggiornata"); // inserimento riusito correttamente
                                            }
                                            // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                            catch (Exception ex) { MessageBox.Show($"Errore Riscrittura Quantità:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                                        }

                                        // INFINE ESEGUO LA SECONDA CHIAMATA ED:
                                        using (SqlCommand cmd = new SqlCommand(queryUpdateOr, connection))
                                        {
                                            // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                            cmd.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                            cmd.Parameters.Add("@UpOr", SqlDbType.Decimal).Value = RisOdecimal;

                                            // PROVA CORRETTA ESECUZIONE
                                            try
                                            {
                                                cmd.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:

                                                // Passo oggetto & quantità
                                                auth.WrtLog((string)riga.Cells["Prodotto"].Value, Arrivato, "Conf. Deposito");
                                                // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                                Console.WriteLine("aggiornando Log ...");

                                                MessageBox.Show("Deposito riuscito", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                            }
                                            // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                            catch (Exception ex) { MessageBox.Show($"Errore Deposito Finale:\n{ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error); }

                                            avanza = true; // & Avanza
                                        }
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nessun cambiamento effettuato", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // Nulla

                                /* avanza = false; // avanza */
                                break;
                            }
                        }
                    }
                    // NON è ARRIVATO NULLA
                    else { MessageBox.Show("Hai selezionato 'No'\nNon verrà Depositato niente.", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); }

                    // AGGIORNO LE MIE TABELLE.
                    auth.LogLoad(dGvCron);
                    auth.DtMag(dGvMagazzino);
                }
            }

            // QUALUNQUE Errore non mi farà Continuare
            catch (Exception eX)
            {
                MessageBox.Show($"Errore conferma:\n{eX}", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        #endregion

        private void btnRiordino_Click(object sender, EventArgs e)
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

        private void bCOpenOrdini_Click(object sender, EventArgs e)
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

        private void btnModeColor_Click(object sender, EventArgs e)
        {
            if (BackColor ==  Color.FromArgb(66, 66, 66))
            {
                BackColor = Color.Azure;
                lblMag.ForeColor = Color.Black;
                lblCronologia.ForeColor = Color.Black;

                // CAMPO RICERCA
                gbSearch.ForeColor = Color.Black;
                lblProdotto.ForeColor = Color.DimGray;
                lblPosizione.ForeColor = Color.DimGray;
                lblCodice.ForeColor = Color.DimGray;
                lblGAD.ForeColor = Color.DimGray;

                // BUTTON
                btnCprelievo.ColoreSfondo = Color.FromArgb(79, 108, 143);
                btnCdep.ColoreSfondo = Color.FromArgb(79, 108, 143);
                iconButton1.ColoreSfondo = Color.FromArgb(79, 108, 143);
                bCOpenOrdini.ColoreSfondo = Color.FromArgb(79, 108, 143);
                bCOpenOrdini.BackColor = Color.Azure;
                iconButton1.BackColor = Color.Azure;
                btnCprelievo.BackColor = Color.Azure;
                btnCdep.BackColor = Color.Azure;
            }
            else
            {
                BackColor = Color.FromArgb(66, 66, 66);
                lblMag.ForeColor = Color.White;
                lblCronologia.ForeColor = Color.White;

                // CAMPO RICERCA
                gbSearch.ForeColor = Color.White;
                lblProdotto.ForeColor = Color.Silver;
                lblPosizione.ForeColor = Color.Silver;
                lblCodice.ForeColor = Color.Silver;
                lblGAD.ForeColor = Color.Silver;

                // BUTTON
                btnCprelievo.ColoreSfondo = Color.FromArgb(110, 181, 255);
                btnCdep.ColoreSfondo = Color.FromArgb(110, 181, 255);
                iconButton1.ColoreSfondo = Color.FromArgb(110, 181, 255);
                bCOpenOrdini.ColoreSfondo = Color.FromArgb(110, 181, 255);
                bCOpenOrdini.BackColor = Color.FromArgb(66, 66, 66);
                iconButton1.BackColor = Color.FromArgb(66, 66, 66);
                btnCprelievo.BackColor = Color.FromArgb(66, 66, 66);
                btnCdep.BackColor = Color.FromArgb(66, 66, 66);
            }
        }

        #region :NewBtnQuanity
        private void iconButton1_Click(object sender, EventArgs e)
        {
            // CLICCO IL BOTTONE PER LA CONFERMA DEGLI ORDINI:
            try
            {
                // Connessione al Database
                using (var connection = auth.dbCall())
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    // Faccio Focus sulla riga da me selezionata
                    DataGridViewRow riga = dGvMagazzino.CurrentRow;
                    // e leggo V. Quantità && V. Ordinato
                    decimal QuantityR = (decimal)riga.Cells["Quantità"].Value;
                    decimal Ord = (decimal)riga.Cells["Ordinato"].Value;

                    if (MessageBox.Show($"Vuoi Confermare l'arrivo e l'immagazzinamento\ndi • {(string)riga.Cells["Prodotto"].Value} • nell archivio?\nConfermi?",
                        "Conferma deposito richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // creo variabile che mi risponde solo true o false
                        bool avanza = false;
                        // & variabile per immagazzinare l'informazione che leggo dal TxT
                        decimal Arrivato = new decimal();

                        // inizio ciclo while
                        while (avanza == false) // 'avanzata' mi permette di uscire dal ciclo while
                        {
                            // RICHIAMO E APRO IL FORMQ PER INSERIMENTO VALORE
                            formQuestion = new FormQ($"{(string)riga.Cells["Prodotto"].Value} Ordinato da Depositare"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                            formQuestion.tBinput.Text = "";
                            // MOSTRO CHE OGGETTO HO SELEZIONATO
                            formQuestion.Text = $"Oggetto Selezionato: {(string)riga.Cells["Prodotto"].Value}";
                            formQuestion.tBinput.MaxLength = 70;
                            if (formQuestion.ShowDialog() == DialogResult.OK)
                            // PRENDO VALORE E:
                            {
                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                {
                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    avanza = false; // Non avanzare
                                }
                                else
                                // LEGGO VALORE INSERITO
                                {
                                    string quantitàArrivata = formQuestion.tBinput.Text;
                                    Arrivato = Convert.ToDecimal(quantitàArrivata); // Sostituisci con quello che c'è scritto

                                    // CALCOLO PER UPDATE
                                    RisultatoORD = Ord - Arrivato; // Ciò che sovrascrivo in Colonna 'Ordinato'
                                    RisultatoDepORD = QuantityR + Arrivato; // Ciò che sovrascrivo in Colonna 'Quantità'

                                    // SE IL RISULTATO DI 'RisultatoORD' risulta inferiore a 0
                                    if (RisultatoORD < 0)
                                    {
                                        // Questo vuol dire che ho inserito un valore più grande di quello che era stato ordinato
                                        MessageBox.Show("Valore confermato maggiore di quello che era Ordinato", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        // PER QUESTO MOTIVO TORNA INDIETRO
                                        avanza = false;
                                    }
                                    else
                                    // SE MAGGIORE O UGUALE A 0 HAI CONFERMATO CHE QUELLO CHE ERA ARRIVATO LO STAI DEPOSITANDO
                                    {
                                        // FACCIO CHIAMATA UPDATE

                                        // per Colonna 'Ordinato'
                                        string queryUpdateOr = $"UPDATE dbo.magazzino SET Ordinato = @UpOr WHERE (id = @pos);";
                                        // per Colonna 'Quantità'
                                        string queryUpdateQtà = $"UPDATE dbo.magazzino SET Quantità = @UpQ WHERE (id = @pos);";

                                        decimal RisOdecimal = Convert.ToDecimal(RisultatoORD); // CONVERTO VALORE PER CORRETTO INSERIMENTO
                                        decimal RisQdecimal = Convert.ToDecimal(RisultatoDepORD); // il valore Quantità nel MySQL equivale a un DECIMAL()

                                        // ESEGUO LA PRIMA CHIAMATA
                                        using (SqlCommand CmDxQ = new SqlCommand(queryUpdateQtà, connection))
                                        {
                                            // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                            CmDxQ.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                            CmDxQ.Parameters.Add("@UpQ", SqlDbType.Decimal).Value = RisQdecimal;

                                            // PROVA CORRETTA ESECUZIONE
                                            try
                                            {
                                                CmDxQ.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                Console.WriteLine("Quantità aggiornata"); // inserimento riusito correttamente
                                            }
                                            // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                            catch (Exception ex) { MessageBox.Show($"Errore Riscrittura Quantità:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                                        }

                                        // INFINE ESEGUO LA SECONDA CHIAMATA ED:
                                        using (SqlCommand cmd = new SqlCommand(queryUpdateOr, connection))
                                        {
                                            // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                            cmd.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                            cmd.Parameters.Add("@UpOr", SqlDbType.Decimal).Value = RisOdecimal;

                                            // PROVA CORRETTA ESECUZIONE
                                            try
                                            {
                                                cmd.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:

                                                // Passo oggetto & quantità
                                                auth.WrtLog((string)riga.Cells["Prodotto"].Value, Arrivato, "Conf. Deposito");
                                                // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                                Console.WriteLine("aggiornando Log ...");

                                                MessageBox.Show("Deposito riuscito", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                            }
                                            // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                            catch (Exception ex) { MessageBox.Show($"Errore Deposito Finale:\n{ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error); }

                                            avanza = true; // & Avanza
                                        }
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nessun cambiamento effettuato", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // Nulla

                                /* avanza = false; // avanza */
                                break;
                            }
                        }
                    }
                    // NON è ARRIVATO NULLA
                    else { MessageBox.Show("Hai selezionato 'No'\nNon verrà Depositato niente.", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); }

                    // AGGIORNO LE MIE TABELLE.
                    auth.LogLoad(dGvCron);
                    auth.DtMag(dGvMagazzino);
                }
            }

            // QUALUNQUE Errore non mi farà Continuare
            catch (Exception eX)
            {
                MessageBox.Show($"Errore conferma:\n{eX}", "ERRORE", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCdep_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = auth.dbCall())
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    // Faccio Focusa sulla riga da me selezionata
                    DataGridViewRow riga = dGvMagazzino.CurrentRow;
                    decimal oldV = (decimal)riga.Cells["Quantità"].Value; // PRENDO VALORE ATTUALE DI QUANTITA'

                    if (MessageBox.Show($"Vuoi Depositare n. di • {(string)riga.Cells["Prodotto"].Value} • nell archivio?\nConfermi?",
                        "Conferma deposito richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // creo variabile che mi risponde solo true o false
                        bool avanza = false;
                        decimal NewV = new decimal();

                        while (avanza == false)
                        {
                            // RICHIAMO E APRO IL FORMQ
                            formQuestion = new FormQ($"Valore di {(string)riga.Cells["Prodotto"].Value} da depositare"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                            formQuestion.tBinput.Text = "";
                            // MOSTRO OGGETTO AL QUALE SI STA OPERANDO
                            formQuestion.Text = $"Oggetto Selezionato: {(string)riga.Cells["Prodotto"].Value}";
                            formQuestion.tBinput.MaxLength = 70;
                            if (formQuestion.ShowDialog() == DialogResult.OK)
                            // PRENDO VALORE E:
                            {
                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                {
                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    avanza = false; // Non avanzare
                                }
                                else
                                // LEGGO VALORE INSERITO
                                {
                                    string quantità = formQuestion.tBinput.Text;
                                    NewV = Convert.ToDecimal(quantità); // Sostituisci con quello che c'è scritto

                                    // CALCOLO LA SOMMA AGGIUNTA DA AGGIORNARE IN UPDATE
                                    RisultatoDEP = oldV + NewV;

                                    // FACCIO CHIAMATA UPDATE
                                    string queryUpdate = $"UPDATE dbo.magazzino SET Quantità = @Up WHERE (id = @pos);";

                                    decimal RisDecimal = Convert.ToDecimal(RisultatoDEP); // CONVERTO VALORE PER CORRETTO INSERIMENTO
                                    // il valore Quantità nel MySQL equivale a un DECIMAL()

                                    using (SqlCommand cmd = new SqlCommand(queryUpdate, connection))
                                    {
                                        // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                        cmd.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                        cmd.Parameters.Add("@Up", SqlDbType.Decimal).Value = RisultatoDEP;

                                        // PROVA CORRETTA ESECUZIONE
                                        try
                                        {
                                            cmd.ExecuteNonQuery(); // Esegui il comando UPDATE

                                            // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:

                                            // Passo oggetto & quantità
                                            auth.WrtLog((string)riga.Cells["Prodotto"].Value, NewV, "Deposito Q.");
                                            // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                            Console.WriteLine("aggiornando Log ...");

                                            MessageBox.Show("Deposito riuscito", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                        }
                                        // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                        catch (Exception ex) { MessageBox.Show($"Errore Deposito Finale: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error); }

                                        avanza = true; // & Avanza
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nessun valore inserito: depositato 0", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); // Sottraggo 0

                                /* avanza = false; // avanza */
                                break;
                            }
                        }
                    }
                    // L'UTENTE NON VUOLE FARE UN DEPOSITO
                    else { MessageBox.Show("Hai selezionato 'No'\nNon verrà Depositato niente.", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); }

                    // AGGIORNO LE MIE TABELLE.
                    auth.LogLoad(dGvCron);
                    auth.DtMag(dGvMagazzino);
                }
            }

            // QUALUNQUE Errore non mi farà Continuare
            catch (Exception eX)
            {
                MessageBox.Show($"Errore:\n{eX}\nnel depositare", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCprelievo_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = auth.dbCall()) // EFFETTUARE CONNESSIONE
                {
                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    // Faccio Focus sulla riga da me selezionata
                    DataGridViewRow riga = dGvMagazzino.CurrentRow;
                    decimal oldVal = (decimal)riga.Cells["Quantità"].Value;

                    // PRENDO INFO ORA
                    string DataOdierna = DateTime.Now.ToString();
                    Console.WriteLine(DataOdierna);


                    // INIZIO AZIONE DI PRELIEVO
                    if (MessageBox.Show($"Vuoi Prelevare n. di • {(string)riga.Cells["Prodotto"].Value} •\ndall' archivio?\nConfermi?",
                        "Conferma prelievo richiesta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // creo variabile che mi risponde solo true o false
                        bool avanza = false;
                        decimal NewVal = new decimal();

                        while (avanza == false)
                        {
                            // RICHIAMO E APRO IL FORMQ
                            formQuestion = new FormQ($"Valore di {(string)riga.Cells["Prodotto"].Value} da prelevare"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi
                            formQuestion.tBinput.Text = "";
                            // MOSTRO OGGETTO SU CUI SI STA FAVENDO OPERAZIONE
                            formQuestion.Text = $"Oggetto Selezionato: {(string)riga.Cells["Prodotto"].Value}";
                            formQuestion.tBinput.MaxLength = 70;
                            if (formQuestion.ShowDialog() == DialogResult.OK)
                            // PRENDO VALORE E:
                            {
                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0"))
                                {
                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                    avanza = false; // Non avanzare
                                }
                                else
                                // LEGGO VALORE INSERITO
                                {
                                    string quantità = formQuestion.tBinput.Text;
                                    NewVal = Convert.ToDecimal(quantità); // Sostituisci con quello che c'è scritto

                                    if (NewVal > oldVal)
                                    {
                                        MessageBox.Show($"Impossibile prelevare {NewVal}{(string)riga.Cells["Misura"].Value} di {(string)riga.Cells["Prodotto"].Value}" +
                                            $"\nvalore più alto di quello presente nel magazzino", "Impossibile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        avanza = false;
                                    }
                                    else // CALCOLO LA SOTTRAZIONE DA AGGIORNARE IN UPDATE
                                    {
                                        RisultatoPrel = oldVal - NewVal;

                                        // RIPORTO RISULATO IN OUTPUT
                                        Console.WriteLine($"Risultato sottrazione: {RisultatoPrel}");


                                        // FACCIO CHIAMATA UPDATE
                                        string queryUpdate = $"UPDATE dbo.magazzino SET  Quantità = @Up WHERE (id = @pos);";

                                        decimal RisDecimal = Convert.ToDecimal(RisultatoPrel);
                                        using (SqlCommand cmd = new SqlCommand(queryUpdate, connection))
                                        {
                                            // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                            cmd.Parameters.AddWithValue("@pos", (int)riga.Cells["id"].Value);
                                            cmd.Parameters.Add("@Up", SqlDbType.Decimal).Value = RisultatoPrel;

                                            // PROVA CORRETTA ESECUZIONE
                                            try
                                            {
                                                cmd.ExecuteNonQuery();

                                                // 2️⃣ PRESENZA SCADENZA?
                                                if (MessageBox.Show($"{(string)riga.Cells["Prodotto"].Value} ha una data di scadenza?\nVuoi inserirla?",
                                                "ins. Scadenza", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                                {
                                                    string scadenza = Convert.ToString(riga.Cells["Scadenza"].Value);

                                                    if (!string.IsNullOrWhiteSpace(scadenza)) // 3️⃣ SI C'è GIà UNA SCADENZA
                                                    {
                                                        // 4️⃣ IL PRODOTTO VECCHIO 'è STATO FINITO'
                                                        if (MessageBox.Show($"Questo prodotto presenta già una data di scadenza\n\nVuoi sovrasciverla?",
                                                        "Sovrascrivi Scadenza", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)   // SUPPONIAMO CHE NON CI SONO PIù OGGETTI APERTI, QUESTO è NUOVO 
                                                        {
                                                            // RICHIAMO E APRO IL FORMQ
                                                            formQuestion = new FormQ($"Sovrascrivi la data di scadenza"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi

                                                            // MOSTRO OGGETTO SU CUI SI STA FAVENDO OPERAZIONE
                                                            formQuestion.Text = $"Inserimento Scadenza (yyyy-MM-dd)";
                                                            formQuestion.tBinput.MaxLength = 70;
                                                            if (formQuestion.ShowDialog() == DialogResult.OK)
                                                            {
                                                                if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0") && (formQuestion.tBinput.Text != "ins data scadenza (yyyy-MM-dd)"))
                                                                //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                                                {
                                                                    MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                                                    avanza = false;
                                                                }
                                                                else
                                                                {
                                                                    // LEGGO COSA è STATO INSERITO
                                                                    string dataup = formQuestion.tBinput.Text;

                                                                    // CHIAMATA AL MySQL PER TABELLA tb_magazzino DOVE AGGIORNO LA DATA
                                                                    string dtasql = "UPDATE [C:\\SQLDATABASE\\DB_MAGTEST.MDF].dbo.magazzino SET Scadenza = @scadup WHERE (id = @posup);";
                                                                    using (SqlCommand cmddateu = new SqlCommand(dtasql, connection))
                                                                    {
                                                                        // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                                                        cmddateu.Parameters.AddWithValue("@posup", (int)riga.Cells["id"].Value);
                                                                        cmddateu.Parameters.Add("@scadup", SqlDbType.Date).Value = dataup;

                                                                        // PROVA CORRETTA ESECUZIONE
                                                                        try
                                                                        {
                                                                            cmddateu.ExecuteNonQuery();

                                                                            MessageBox.Show("Data scadenza sovrascitta", "ins scadenza", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                                                        }
                                                                        // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                                                        catch (Exception ex)
                                                                        {
                                                                            MessageBox.Show($"Errore sovrascrizione data di scadenza:\n{ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                                            avanza = true;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                            else
                                                            {
                                                                MessageBox.Show("Nessun scadenza inserita", "Annullato!", MessageBoxButtons.OK, MessageBoxIcon.Stop); // AGGIUNGI NULLA
                                                            }
                                                        }
                                                        else
                                                        {
                                                            MessageBox.Show("Data di scadenza non aggiornata", "Scadenza", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                                            // SUPPONIAMO QUINDI CHE VADA A CERCARE IL PRODOTTO GIà UTILIZZATO E CHE LO FINISCA
                                                        }
                                                    }
                                                    else    // NON ESISTE SCADENZA GIà INSERITA IN PRESENZA
                                                    {
                                                        // RICHIAMO E APRO IL FORMQ
                                                        formQuestion = new FormQ($"Inserisci data di scadenza"); // Ciò che mi fa fare la richiesta per l'aggiunta del pezzi minimi

                                                        // MOSTRO OGGETTO SU CUI SI STA FAVENDO OPERAZIONE
                                                        formQuestion.Text = $"Inserimento Scadenza (yyyy-MM-dd)";
                                                        formQuestion.tBinput.MaxLength = 70;
                                                        if (formQuestion.ShowDialog() == DialogResult.OK)
                                                        {
                                                            if ((formQuestion.tBinput.Text == "") || (formQuestion.tBinput.Text == "0") && (formQuestion.tBinput.Text != "ins data scadenza (yyyy-MM-dd)"))
                                                            //SE NON PRESENTE DICO DI INSERIRNE UNO VALIDO
                                                            {
                                                                MessageBox.Show("Inserisci un valore", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                                                avanza = false;
                                                            }
                                                            else
                                                            {
                                                                // LEGGO COSA è STATO INSERITO
                                                                string datains = formQuestion.tBinput.Text;

                                                                // CHIAMATA AL MySQL PER TABELLA tb_magazzino DOVE AGGIORNO LA DATA
                                                                string dtains = "UPDATE dbo.magazzino SET Scadenza = @scadins WHERE (id = @posins);";
                                                                using (SqlCommand cmddateins = new SqlCommand(dtains, connection))
                                                                {
                                                                    // PASSO I PARAMETRI DI POSIZIONE & NUOVO VALORE
                                                                    cmddateins.Parameters.AddWithValue("@posins", (int)riga.Cells["id"].Value);
                                                                    cmddateins.Parameters.AddWithValue("@scadins", datains);

                                                                    // PROVA CORRETTA ESECUZIONE
                                                                    try
                                                                    {
                                                                        cmddateins.ExecuteNonQuery(); // Esegui il comando UPDATE

                                                                        MessageBox.Show("Data scadenza inserita", "ins scadenza", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                                                    }
                                                                    // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                                                    catch (Exception ex)
                                                                    {
                                                                        MessageBox.Show($"Errore inserimento data di scadenza:\n{ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                                        avanza = true;
                                                                    }
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            MessageBox.Show("Nessun scadenza inserita", "Annullato!", MessageBoxButtons.OK, MessageBoxIcon.Stop); // AGGIUNGI NULLA
                                                        }
                                                    }
                                                }
                                                else // NO NESSUNA SCADENZA
                                                {
                                                    MessageBox.Show("Nessuna data di scadenza inserista", "Scadenza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                                }

                                                // FUNZIONE PER LA CRONOLOGIA MOVEMENTI:

                                                // Passo oggetto & quantità
                                                auth.WrtLog((string)riga.Cells["Prodotto"].Value, NewVal, "Prelievo Q.");
                                                // Sono i dati che do da scrivere nel log, per vedere i movimenti effettuati dagli utenti
                                                Console.WriteLine("aggiornando Log ...");

                                                MessageBox.Show("Prelievo riuscito", "", MessageBoxButtons.OK, MessageBoxIcon.Information); // inserimento riusito correttamente
                                            }
                                            // Se qualcosa va storto eseguirà istantaneamente messaggio di Errore
                                            catch (Exception ex) { MessageBox.Show($"Errore Prelevato Finale: {ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Error); }

                                            avanza = true; // & Avanza
                                        }
                                    }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Nessun valore inserito: prelevato 0", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); // Sottraggo 0

                                /* avanza = false; // avanza */
                                break;
                            }
                        }
                    }
                    // L'UTENTE NON VUOLE FARE NESSUN PRELIEVO
                    else { MessageBox.Show("Hai selezionato 'No'\nNon verrà Prelevato niente.", "", MessageBoxButtons.OK, MessageBoxIcon.Stop); }

                    // AGGIORNO LE MIE TABELLE.
                    auth.LogLoad(dGvCron);
                    auth.DtMag(dGvMagazzino);
                }
            }

            // QUALUNQUE Errore non mi farà Continuare
            catch (Exception eX)
            {
                MessageBox.Show($"Errore:\n{eX}\nnel prelievo", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void DataBaseVersion(object sender, EventArgs e)
        {
            /*
             * VERSIONE 1.0.0
             Prima versione del Progetto 12/01/26 (Meeting)

             * VERSIONE 1.1.0
             Cambio da Server MySQL a SQL Microsoft
             Piccolo cambiamento: button2 da Torna Verso Magazzino Vetreria → a Visualizzazione Tab Ri-Ordino & Beta Testing

             * VERSIONE 1.2.0
             Cambio da Nominativo ➡️ a e-mail
             Modifica ruoli (2, 1, 0)
                0. Ruolo regular user: può accedere solo alla pagina principale ed effettuare Prelievi/Depositi
                1. Accede alla Pagina Super User può fare tutto ed essere cancellato
                2. non può essere cancellato dal database
             Nuovi btn di Cambio Ruole e Cambio Mail
             Invio Mail a tutte le persone che hanno ruolo 1
             
                 * VERSIONE 1.2.1
                 Fix generali
                    1. Cambio icona btn LogOut & ArriviOggetti
                    2. Reso Invisibile btnLogOut
                    3. fix del ciclo while nel btnPrelievo
                    4. Cambio icone delle Pagine
                 * VERSIONE 1.2.2
                 Fix Login:
                    1. Fix tBpercosi --> adesso salva il percoso ogni volta che entro
                    ( la Funzione Get_Load non era utilizzata )
                    ( per utilizzarla l'ho inserita all'avvio della Pagina Login
                        SOLUZIONE:
                        1. Apri LoginPage in modalità Designer 
                        2. Clicca sul Form (sfondo grigio)
                        3. Nella finestra Proprietà -→ Vai al fulmine ⚡ (Eventi)
                        4. Trova Load e scrivi: 'Get_Load'
                    )

             * VERSIONE 1.3.0
             NUOVA FUNZIONE:
                Modifica da DataGrid se necessaria
                            ⇓⇓⇓⇓⇓⇓⇓⇓⇓⇓⇓⇓            
                Proprietà CellBeginEdit → Leggo cosa c'era nella cella
                Proprietà CellEndEdit → Quando esco dalla cella chiedo se si vuole confermareù
                                        ciò che è stato cambiato, quindi salvarlo nel file .mdf
                                        NON POSSO MODIFICARE: (ReadOnly)
                                            • Quantità
                                            • Ordine
                                            • Scadenza
                                        
             * VERSIONE 1.4.0
             AGGIORNAMENTO PARTE GRAFICA:
                Modifica effettuata a Pulsanti, Colori dell'applicazione & Vari Fix Generali
             * VERSIONE
            */
        }
    }
}
