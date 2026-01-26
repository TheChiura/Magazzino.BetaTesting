using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace MagazzinoCode
{
    class auth
    {

        // Percorso del Database
        public static string PercorsoDB;
        public static string PercorsoDT;

        // LA MIA CONNESSIONE AL DB
        static SqlConnection Conn { get; set; } = new SqlConnection(auth.PercorsoDT);

        public static class Variabili   // Variabili del Progetto
        {
            #region :Variabili

            // dati di Login
            public static string USR { get; set; }
            public static string ID { get; set; }
            public static string Role { get; set; }

            // TABELLE:
            
            public static DataTable DTLog = new DataTable(); // MOVIMENTI

            public static DataTable DtMagazzino = new DataTable(); // TUTTO QUELLO CHE C'è NEL MAGAZZINO

            public static DataTable DtOrdini = new DataTable(); // TABELLA RIORDINO
            // VARIABILE TABELLA SCADENZE
            public static DataTable dtScadenze = new DataTable();

            // Variabile statica per memorizzare istanza pagine
            public static Pages.RiOrdinoTab RiOpen = null; // DEVO POTER RICHIAMARE PER NON ESSERE APERTO PIù VOLTE TRA PaginaDataBase & SuperUserView

            #endregion
        }

        public static SqlConnection dbCall()
        {
            var connection = new SqlConnection(PercorsoDT);
            connection.Open();
            return connection;
        }

        // PlaceHolder dei TextBox
        #region: placeHolder
        public static void PlaceHolder(TextBox textBox, string placeholder)
        {
            /*
             * Variabili da Passare per poter Funzionare:
                1. textBox = Riferimento a quale 'tB' vogliamo usare
                2. placehoder = Cosa voglio scritto
            */

            textBox.Text = placeholder; // a textBox dico che adesso il suo valore equivale alla string 'placeholder'
            textBox.ForeColor = System.Drawing.Color.Gray; // e do Colore Grigio

            // Se si è selezionato il TextBox, se si 'Enter' qualcosa:
            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = ""; // Porta a vuoto
                    textBox.ForeColor = System.Drawing.Color.Black; // Colore di nuovo Nero
                }
            };

            // se il campo è stato 'lasciato'
            textBox.Leave += (s, e) =>
            {   // ed al suo interno è vuoto:
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    // Riporta testo (grigio)
                    textBox.Text = placeholder;
                    textBox.ForeColor = System.Drawing.Color.Gray;
                }
            };
        }
        // PLACEHOLDER PER PASSWORD
        public static void PswPlaceHolder(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = System.Drawing.Color.Gray;
            textBox.UseSystemPasswordChar = false; // Metodo per 'nascondere' il testo

            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = System.Drawing.Color.Black;
                    textBox.UseSystemPasswordChar = true;
                    // La funzione UseSystemPasswordChar settata a true mi permette
                    // di sovrescrivere il testo che inserisco con i '•' per censura
                    // ↪ invece di dover andare fino su Property 👉 PasswordChar e dover inserire
                    //   manualmente il 'pallino' per censura; questa funzione lo fa in automatico
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.UseSystemPasswordChar = false;
                    textBox.Text = placeholder;
                    textBox.ForeColor = System.Drawing.Color.Gray;
                }
            };
        }
        #endregion

        // LOG
        #region :LogMovimenti

        // void SCRITTURA:
        // Ho 3 variabili da inserire: saranno quelle per la chiamata MySQL
        public static void WrtLog(string oggetto, decimal numeropezzi, string operazione)
        {
            try
            {
                // Richiamo la connessione al SQL Server 2019
                using (var connection = auth.dbCall())
                {
                    if (connection.State == ConnectionState.Closed)
                        connection.Open(); // se la connessione è spenta, allora l'accendo

                    // creo query chiamata SQL per inserimento VALUES necessarie al nuovo dbo.logmoves
                    string query = $"INSERT INTO logmoves (Utente, Oggetto, Operazione, NumeroPezzi) VALUES ('{auth.Variabili.USR}', '{oggetto}', '{operazione}', @n);";
                    
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.Add("@n", SqlDbType.Decimal).Value = numeropezzi;
                        // Passo valore di quantità in modo che la mia query sia corretta
                        // Evito così errori con i valori in 'Decimal'

                        cmd.ExecuteNonQuery(); // Forzo eseguzione
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore al LOG" + ex.ToString());
            }
        }

        // dT Movimento Log
        public static void LogLoad(DataGridView Tabella)
        // Creo direttamente fra () la variabile 'Tabella' per non dover usare "using{}"
        {
            try
            {
                // Richiamo la connessione al SQL Server
                using (var connection = auth.dbCall())
                {
                    if (connection.State == ConnectionState.Closed)
                        connection.Open();

                    // query richiesta (dove chiedo solo certi dati) & con connessione 
                    using (SqlCommand qSelc = new SqlCommand("select * FROM logmoves order by DataReg DESC", connection))
                    {
                        // Proprietà 'Adapter' che userò per poter riempire la DataGridView
                        using (SqlDataAdapter sda = new SqlDataAdapter(qSelc))
                        {
                            auth.Variabili.DTLog.Clear(); // Ripulisco la mia nuova Tabella
                            sda.Fill(auth.Variabili.DTLog); // Riempo con dati presi dalla query 'qSelc'
                            Tabella.DataSource = auth.Variabili.DTLog; // Passo tutto al DataGrid

                            connection.Close();

                            Tabella.Columns["id_log"].Visible = false; // Porto id_login ad non visibile
                            Tabella.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                            Tabella.Columns["NumeroPezzi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                            Tabella.Columns["NumeroPezzi"].HeaderText = "Quantità"; // Sostituisco il nome della colonna "NumeroPezzi"
                            
                            Tabella.Columns["DataReg"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                            Tabella.Columns["DataReg"].HeaderText = "Data"; // Sostituisco il nome della colonna "DataReg"

                            Tabella.RowHeadersVisible = false; // Tolgo colonna di selezione riga a Sx
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion

        // DataGrids
        #region :dT
        public static void DtRiordino()
        {
            using (var Conns = auth.dbCall())
            {
                if (Conns.State == ConnectionState.Closed)
                    Conns.Open();

                // query richiesta (dove chiedo solo certi dati) & connessione 
                SqlCommand ComandoSelect = new SqlCommand("SELECT * FROM [riordino];", Conns);
                // Proprietà 'Adapter' riempo la DataGridView
                using (SqlDataAdapter upda = new SqlDataAdapter(ComandoSelect))
                {
                    DataGridView TabView = new DataGridView();
                    auth.Variabili.DtOrdini.Clear(); // Ripulisco
                    upda.Fill(auth.Variabili.DtOrdini); // Riempo con tutti i miei dati
                    TabView.DataSource = auth.Variabili.DtOrdini; // Passo tutto al DataGrid

                    if (Conns.State == ConnectionState.Open)
                        Conns.Close();
                }
            }

                
        }

        public static void DtMag(DataGridView TabView)
        {
            // Richiamo la connessione al SQL Server 2019
            using (var connection = auth.dbCall())
            {
                if (connection.State == ConnectionState.Closed)
                    connection.Open();

                // query richiesta (dove chiedo solo certi dati) & connessione 
                using (SqlCommand qSelc = new SqlCommand("select * FROM [magazzino] order by [Prodotto]", connection))
                {
                    // Proprietà 'Adapter' che userò per poter riempire la DataGridView
                    using (SqlDataAdapter sda = new SqlDataAdapter(qSelc))
                    {
                        auth.Variabili.DtMagazzino.Clear(); // Ripulisco
                        sda.Fill(auth.Variabili.DtMagazzino); // Riempo con tutti i miei dati
                        TabView.DataSource = auth.Variabili.DtMagazzino; // Passo tutto al DataGrid

                        connection.Close();
                    }

                }

            }
        }
        #endregion

        // Invio Mails
        #region :Mail

        // DEVO CREARE UNA TABELLA CHE MI PERMETTA DI LEGGERE CHE SCADENZE HO
        public static void dataGridScadenze()
        {
            using(var CONNECT = auth.dbCall())
            {
                if (CONNECT.State == ConnectionState.Closed)
                    CONNECT.Open();
                // Prendo 'Prodotto', 'Quantità' e 'Scadenza' 
                // IN TUTTI I CAMPI DOVE SCADENZA NON EQUIVALE A NULL
                string CommandText = "SELECT [Prodotto], [Quantità], [Codice], [Scadenza] FROM [magazzino] WHERE [Scadenza] IS NOT NULL;";
                using (SqlCommand ComandoSQL = new SqlCommand(CommandText, CONNECT))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(ComandoSQL))
                    {
                        using (DataTable dt = new DataTable())  // creo la tabella
                        {
                            dt.Clear(); // Ripulisco
                            sda.Fill(dt); // Riempo con tutti i miei dati

                            auth.Variabili.dtScadenze = dt; // salvo la DataTable
                        }
                    }
                }
            }
            
        }
        #region :Verifiche
        // VERIFICA PRESENZE OGGETTI:

        // FUNZIONE x LETTURA PRESENZA OGGETTI NEL DATABASE DI RIORDINO
        public static bool CiSonoOggettiDaOrdinare()
        {
            using (var Conns = auth.dbCall())
            {
                // chiamata al SQL
                string query = "SELECT COUNT(*) FROM [riordino];";

                if (Conns.State == ConnectionState.Closed)
                    Conns.Open(); // APRO CONNESSIONE SE CHIUSA

                using (SqlCommand cmd = new SqlCommand(query, Conns))
                {
                    //connection.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0; // Leggo se ci sono gli oggetti
                }
            }
            
        }
        private static bool CiSonoScadenze()
        {
            using (var Conns = auth.dbCall())
            {
                // chiamata al SQL Server
                string query = "SELECT COUNT(*) FROM [magazzino] WHERE Scadenza IS NOT NULL;";

                if (Conns.State == ConnectionState.Closed)
                    Conns.Open(); // APRO CONNESSIONE SE CHIUSA

                using (SqlCommand cmd = new SqlCommand(query, Conns))
                {
                    //connection.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }
        #endregion

        // QUI CREO UN METODO PER FARE UNA TABELLA 'BRUTTA' COSì DA AVERE UN QUALCOSA DI IMBASTITO NELLA MAIL
        private static string CreaTabellaTesto(DataTable dt)
        {
            StringBuilder sb = new StringBuilder();

            // Header = Titoli delle tabelle
            foreach (DataColumn col in dt.Columns) // PER OGNI COLONNA DELLA TABELLA CHE GLI PASSO
                sb.Append(col.ColumnName.PadRight(25)); // SCRIVIMI IL TESTO E METTIGLI DEL PADDING A DESTRA DI n.

            // ADESSO DIVIDI IL TUTTO CON DEI TRATTINI
            sb.AppendLine();
            sb.AppendLine(new string('-', dt.Columns.Count * 30)); // 

            // Righe
            foreach (DataRow row in dt.Rows)
            {
                foreach (var item in row.ItemArray)
                    sb.Append(item.ToString().PadRight(25));

                sb.AppendLine();
            }

            return sb.ToString();
        }

        #region :InvioMail
        public static bool InviaEmail()
        {
            try
            {
                // Prendo la mia variabile dove ho tutti i dati della mia Tabella 'tb_riordino'
                DataTable dt = auth.Variabili.DtOrdini;

                if (dt.Rows.Count == 0)
                    return false; // niente da inviare

                // CREO CORPO DEL MESSAGGIO
                string corpoMail = "Nel database sono presenti prodotti da ordinare." +
                    "\n👉 Ecco quali oggetti hanno raggiunto la soglia di riordino:\n\n" +
                    CreaTabellaTesto(dt) +
                    "\n\n • Email generata automaticamente dal sistema • ";

                // VARIABILE CON FUNZIONE MAIL MESSAGE
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("scuola.marco.2020@gmail.com"); // assegno mail mittente

                // DESTINATARI
                /*
                mail.To.Add("scuola.marco.2020@gmail.com"); // assegno a chi deve essere inviata da codice
                                                            //mail.To.Add("");*/

                using (var connect = auth.dbCall())
                {
                    string query = "SELECT email FROM [listuser] WHERE ruolo = '1'";

                    if (connect.State == ConnectionState.Closed)
                        connect.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connect))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            mail.To.Add(reader["email"].ToString());
                        }
                    }
                }

                if (mail.To.Count == 0)
                {
                    MessageBox.Show("Non ci sono destinatari per l'email.\nNessuna email inviata.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false; // Nessuna email inviata
                }

                mail.Subject = "ATTENZIONE: Oggetti da Ordinare"; // TITOLO MAIL

                // Body della mail da fornire testo
                mail.Body = corpoMail;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)) // Client da cui inviare
                {
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential("scuola.marco.2020@gmail.com", "affn mhka gzer xmkt"); // INFORMAZIONI MITTENTE NECESSARIE AL 'smtp'

                    smtp.Send(mail); // INVIA MAIL ← SE FALLISCE, LANCIA ECCEZIONE
                }
                return true; // ✅ INVIO RIUSCITO
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore invio email:\n{ex.Message}");
                return false; // ❌ INVIO FALLITO
            }
        }
        private static bool InviaEmailScadenze()
        {
            try
            {
                DataTable dt = auth.Variabili.dtScadenze;

                if (dt.Rows.Count == 0)
                    return false; // niente da inviare

                // CREO CORPO DEL MESSAGGIO
                string corpoMail = "Nel database sono presenti prodotti in scadenza" +
                    "\n👉 Ecco quali oggetti stanno raggiungendo una scadenza:\n\n" +
                    CreaTabellaTesto(dt) +
                    "\n\n • Email generata automaticamente dal sistema • ";

                // NUOVA VARIABILE CON FUNZIONE MAIL MESSAGE
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("scuola.marco.2020@gmail.com"); // assegno mail mittente

                // assegno a chi deve essere inviata da codice
                using (var connect = auth.dbCall())
                {
                    string query = "SELECT email FROM [listuser] WHERE ruolo = '1'";
                    // PER TUTTE LE PERSONE CHE HANNO COME RUOLO = '1' AGGIUNGI COME DESTINATARIO
                    if (connect.State == ConnectionState.Closed)
                        connect.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connect))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            mail.To.Add(reader["email"].ToString());
                        }
                    }
                }
                if (mail.To.Count == 0)
                {
                    MessageBox.Show("Non ci sono destinatari per l'email.\nNessuna email inviata.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false; // Nessuna email inviata
                }
                mail.Subject = "ATTENZIONE: Oggetti in Scadenza"; // TITOLO MAIL

                // Body della mail da fornire testo
                mail.Body = corpoMail;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)) // METODO PER INVIARE MAIL (idk)
                {
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential("scuola.marco.2020@gmail.com", "affn mhka gzer xmkt"); // INFORMAZIONI MITTENTE NECESSARIE AL 'smtp'

                    smtp.Send(mail); // INVIA MAIL ← SE FALLISCE, LANCIA ECCEZIONE
                }
                return true; // ✅ INVIO RIUSCITO
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore invio email:\n{ex.Message}");
                return false; // ❌ INVIO FALLITO
            }
        }
        #endregion

        // CONTROLLA SE HO QUALCHE MAIL DA MANDARE
        public static void ControllaEInviaEmail()
        {
            try
            {   // PROVA A VEDERE SE C'È BISOGNO DI MANDARLA

                // Avvio i DataTable
                auth.DtRiordino();
                auth.dataGridScadenze();
                // 🔴 FONDAMENTALE PER POTER MANDARE LE MAIL

                // ✅ PROVO A MANDARE LA MAIL
                if (CiSonoOggettiDaOrdinare())
                {
                    try
                    {
                        if (!InviaEmail())
                            return;
                    }
                    catch (Exception eX)
                    {
                        MessageBox.Show($"Invio mail fallito. Nessun dato modificato.\n{eX.Message}", "Verifica", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
                if (CiSonoScadenze())
                {
                    if (InviaEmailScadenze())
                    {
                        using (var CONS = auth.dbCall())
                        {
                            if (CONS.State == ConnectionState.Closed)
                                CONS.Open();
                            // chiamata al MySQL
                            string query = "UPDATE [magazzino] SET [Scadenza] = NULL WHERE [Scadenza] IS NOT NULL;";
                            /*
                                * Chiamata:
                                UPDATE tb_magazzino
                                SET Scadenza = NULL
                                WHERE Scadenza IS NOT NULL;
                                */

                            // MI CONNETTO AL DATABASE
                            using (SqlCommand cmdup = new SqlCommand(query, CONS))
                            {
                                try
                                {
                                    cmdup.ExecuteNonQuery();
                                    Console.WriteLine("Scadenze Resettate");
                                }
                                catch (Exception eX) { MessageBox.Show("Cosa è andato storto: " + eX.Message); }
                            }
                            Console.WriteLine("Riuscito, Scadenze inviate");
                        }
                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore con email:\n" + ex.Message, "Mail non inviata", MessageBoxButtons.OK, MessageBoxIcon.Error); // Err
            }
        }
        #endregion
    }
}
