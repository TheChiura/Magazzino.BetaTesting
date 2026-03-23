using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MagazzinoCode
{
    public partial class LoginPage : Form
    {
        #region :Variabili

        // CREO LE MIE LISTE
        private List<string> id_user = new List<string>();
        private List<string> usr = new List<string>();
        private List<string> pwd = new List<string>();
        private List<string> nominativo = new List<string>();
        private List<string> ruolo = new List<string>();

        // CONNESSIONE
        SqlConnection Conn { get; set; }
        SqlCommand ComandoSQL { get; set; }

        // FILTRO PER SELEZIONE FILE SOLO DI TIPO .mdf
        OpenFileDialog PercorsoDB { get; set; } = new OpenFileDialog { Filter = "MDF|*.mdf" };

        // VARIABILE CHE LETTE ULTTIMO REG
        public static DateTime letto { get; set; }
        #endregion
        public LoginPage()
        {
            InitializeComponent();

            // richiamo le funzioni per inserire placeHolder nei TextBox
            auth.PlaceHolder(tBusr, "ins username");
            auth.PswPlaceHolder(tBpwd, "ins password");

            this.MaximizeBox = false; // TOLGO POSSOBILITà DI METTERE A SCHERMO INTERO L'APP

            // Tolgo Btn Vecchio
            btnLog.Enabled = false;
            btnLog.Visible = false;
        }

        // CONNESSIONE TRAMITE FILE .mdf
        #region :Connessione
        private void Get_Load(object sender, EventArgs e)
        {
            auth.PercorsoDB = Properties.Settings.Default.PercorsoDB; // GO → Settings.Designer.cs
            tBpercorsi.Text = auth.PercorsoDB; // PASSO SUBITO QUELLO CHE HO NELLA tBpercorsi ALLA VARIABILE SALVATA

            auth.PercorsoDT = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" + auth.PercorsoDB + ";Integrated Security=True;";
            
            Conn = new SqlConnection(auth.PercorsoDT); // Connessione
            ComandoSQL = new SqlCommand("", Conn); // VARIABILI PER FARE LE CHIAMATE AL DB
        }

        // FUNZIONE PER LETTURA VALORE Ultimo Invio
        // MI SERVE PER CAPIRE SE OGGI HO GIà INVIATO UNA MAIL
        public void quandoLast()
        {
            using (var Cons = auth.dbCall())
            {
                // Mi connetto
                if (Cons.State == ConnectionState.Closed)
                    Cons.Open();

                // PRENDO L'ULTIMA DATA CHE è STATA UPGREDATA
                string CommandText = "SELECT [ultimoregistrata] FROM [ultimoreg] WHERE (info = 'venerdi');";

                // LA ESEGUO & LEGGO
                SqlCommand read = new SqlCommand(CommandText, Cons);
                SqlDataReader reader = read.ExecuteReader();

                // INSERISCO CIò CHE LEGGO
                if (reader.Read()) // Assicurati che ci sia una riga
                {
                    letto = (DateTime)reader["ultimoregistrata"]; // Puoi anche usare reader[0] se non conosci il nome della colonna
                    Console.WriteLine(letto);
                }
            }

        }

        private void btnChangeDirect_Click(object sender, EventArgs e)
        {
            if (PercorsoDB.ShowDialog() == DialogResult.OK)
            {
                // QUELLO CHE LEGGO LO SCRIVO NELLA auth.PercorsoDB
                auth.PercorsoDB = PercorsoDB.FileName;
                tBpercorsi.Text = auth.PercorsoDB;
                
                // SALVO IL PERCORSO FILE ALL'INTERNO DEL → Settings.Design.cs
                Properties.Settings.Default.PercorsoDB = auth.PercorsoDB;
                Properties.Settings.Default.Save();

                // query DI CONNESSIONE AL DB
                auth.PercorsoDT =
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename="
                     + auth.PercorsoDB +
                     ";Integrated Security=True;";

                /*
                 * Conn.ConnectionString = auth.PercorsoDT;
                    UNA VOLTA INSERITO IL PERCOSO: Conn.get RESTITUISCE 'null'
                    ERROR: 'Riferimento a un oggetto non impostato su un'istanza di oggetto.'
                
                HO BISOGNO DI COMMENTARLO, CIò COMPORTA L'INSERIMENTO DEL PERCOSO NECESSARIO DI 2 VOLTE
                FUNZIONA Sì MA PRESENTA QUESTO PICCOLO ERRORE
                 */
                if (Conn != null)
                    Conn.Dispose();

                Conn = new SqlConnection(auth.PercorsoDT); // Connessione
                ComandoSQL = new SqlCommand("", Conn); // VARIABILI PER FARE LE CHIAMATE AL DB

                ComandoSQL.Connection = Conn;
                auth.dbCall();
            }
            Console.WriteLine(auth.PercorsoDB);
            Console.WriteLine(auth.PercorsoDT);
        }
        #endregion

        #region :infoLogin
        // EFFETTUO LOGIN E STAMPO IN OUTPUT I DATI PER IL LOGIN
        public void LoginAccesso()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(auth.PercorsoDT))
                {
                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    SqlCommand call = new SqlCommand("", conn);
                    // Collegamento alla mia tabella
                    call.CommandText = "SELECT * FROM [listuser];";
                    SqlDataReader reader = call.ExecuteReader();

                    // RIPULISCO LE MIE LISTE
                    id_user.Clear();
                    usr.Clear();
                    pwd.Clear();
                    nominativo.Clear();
                    ruolo.Clear();

                    // Mentre leggo:
                    while (reader.Read())
                    {
                        // ogni volta che leggi, stampami in output ogni credenzile che hai letto
                        // ogni volta che leggi, appendimi (Add) alla lista il dato
                        Console.Write(Convert.ToString($"{reader["id_user"]}"));
                        id_user.Add(Convert.ToString(reader["id_user"]));

                        Console.Write($"\t{reader["usr"]}");
                        usr.Add(reader["usr"].ToString());

                        Console.Write(Convert.ToString($"\t{reader["pwd"]}"));
                        pwd.Add(Convert.ToString(reader["pwd"]));

                        Console.Write($"\t{reader["email"]}");
                        nominativo.Add(reader["email"].ToString());

                        Console.Write(Convert.ToString($"\t{reader["ruolo"]}\n"));
                        ruolo.Add(Convert.ToString(reader["ruolo"]));
                    }

                    // VERIFICA CORRETTO FUNZIONAMENTO '.Add'
                    for (int i = 0; i < id_user.Count; i++)
                    {
                        Console.WriteLine($"{id_user[i]}\t{usr[i]}\t{pwd[i]}\t{nominativo[i]}\t{ruolo[i]}");
                        // vedo quello che prendo dalla connessione
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void LoggedUser()
        {
            SqlCommand callS = new SqlCommand("", Conn);

            if (Conn.State == ConnectionState.Closed)
                Conn.Open();
            // Variabili lette da textBox e da inserire nella Chiamata MySQL
            string user = tBusr.Text;
            string pwd = tBpwd.Text;

            // chiamata dove prendo: id, user, password e ruolo dal database
            callS.CommandText = $"select [id_user], [usr], [pwd], [ruolo] FROM [listuser] where usr = '{user}' AND pwd = '{pwd}';";

            SqlDataReader reader = callS.ExecuteReader();

            // Leggo ciò che mi entra e ...
            if (reader.Read())
            {
                // Recupero i dati
                int id = (int)reader["id_user"];
                string userACC = reader["usr"].ToString();
                string ruolo = reader["ruolo"].ToString();

                // Salvo Dati presi
                auth.Variabili.ID = id.ToString();
                auth.Variabili.USR = userACC;
                auth.Variabili.Role = ruolo;

                // Verifica di funzionamento
                Console.WriteLine($"log:\n• user: {userACC};\n• ID: {id}");
            }
            else
            {
                // problema con la connessione MySQL ⏬
                MessageBox.Show("Errore al MySQL");
            }

        }

        #endregion

        private void btnLog_Click(object sender, EventArgs e)
        {
            if (tBpercorsi.Text == "")
            {
                MessageBox.Show("Errore:\nDevi prima scegliere il database\nSeleziona un percorso file corretto", "File non Selezionato", MessageBoxButtons.OK, MessageBoxIcon.Error);

                tBusr.Clear();
                tBpwd.Clear();

                // Rimetto i PlaceHolder
                auth.PlaceHolder(tBusr, "ins username");
                auth.PswPlaceHolder(tBpwd, "ins password");
            }
            else
            {
                #region :InvioMail
                // INVIO DELLA MAIL PRIMA DI VERIFICARE LOGIN CORRETTO
                quandoLast();
                if (DateTime.Now.Date != letto.Date)
                {
                    if (DateTime.Today.DayOfWeek == DayOfWeek.Friday && DateTime.Now.Hour >= 9 && DateTime.Now.Hour <= 17)
                    {
                        auth.ControllaEInviaEmail();

                        // ADESSO AGGIORNO LA DATA NELLA TABELLA:
                        // chiamo il database
                        using (var ConVar = auth.dbCall())
                        {
                            if (ConVar.State == ConnectionState.Closed)
                                ConVar.Open();

                            // UPGREDO LA DATA COSì CHE NON REINVIO DI NUOVO LE MAIL
                            string qinfo = "UPDATE [ultimoreg] SET [ultimoregistrata] = @now WHERE (info = 'venerdi');";
                            using (SqlCommand cmd = new SqlCommand(qinfo, ConVar))
                            {
                                cmd.Parameters.Add("@now", SqlDbType.DateTime).Value = DateTime.Now;
                                try
                                {
                                    cmd.ExecuteNonQuery();
                                    Console.WriteLine("Update data");
                                }
                                catch (Exception eX) { Console.WriteLine($"Errore update: {eX.Message}"); }
                            }
                        }

                    }
                    else
                        Console.WriteLine("Non è ancora Venerdì");
                }
                else
                    Console.WriteLine("Mail già inviata oggi");
                #endregion

                // VERIFICA MAIL FATTA? → PROCEDI CON LOGIN
                LoginAccesso();

                // Se Non viene inserito nulla nel codice allora mostra un messaggio:
                if ((tBusr.Text == "") || (tBpwd.Text == ""))
                {
                    MessageBox.Show("ATTENZIONE! \nInserisci credenziali valide.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            ;
                if ((usr.Contains(tBusr.Text)) && (pwd.Contains(tBpwd.Text)))
                {
                    Console.WriteLine("ACCESSO ACCONSENTITO");

                    // Avvio il 'void' di login per salvare i miei dati
                    LoggedUser();

                    // Apro Il Programma
                    Pages.DataBasePage DBPage = new Pages.DataBasePage();
                    // SE VIENE CHIUSA QUESTA NUOVA WinForm FERMO ANCHE IL PROGRAMMA
                    DBPage.FormClosed += (s, args) => this.Close();

                    DBPage.Show();
                    this.Hide();
                    //Nascondo il FormLoginView
                }
                else
                {
                    MessageBox.Show("Credenziali errate\nControllare username o password.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    tBusr.Clear();
                    tBpwd.Clear();
                }
            }
            
        }

        private void btnTransparentCustom1_Click(object sender, EventArgs e)
        {
            if (tBpercorsi.Text == "")
            {
                MessageBox.Show("Errore:\nDevi prima scegliere il database\nSeleziona un percorso file corretto", "File non Selezionato", MessageBoxButtons.OK, MessageBoxIcon.Error);

                tBusr.Clear();
                tBpwd.Clear();

                // Rimetto i PlaceHolder
                auth.PlaceHolder(tBusr, "ins username");
                auth.PswPlaceHolder(tBpwd, "ins password");
            }
            else
            {
                #region :InvioMail
                // INVIO DELLA MAIL PRIMA DI VERIFICARE LOGIN CORRETTO
                quandoLast();
                if (DateTime.Now.Date != letto.Date)
                {
                    if (DateTime.Today.DayOfWeek == DayOfWeek.Friday && DateTime.Now.Hour >= 9 && DateTime.Now.Hour <= 17)
                    {
                        auth.ControllaEInviaEmail();

                        // ADESSO AGGIORNO LA DATA NELLA TABELLA:
                        // chiamo il database
                        using (var ConVar = auth.dbCall())
                        {
                            if (ConVar.State == ConnectionState.Closed)
                                ConVar.Open();

                            // UPGREDO LA DATA COSì CHE NON REINVIO DI NUOVO LE MAIL
                            string qinfo = "UPDATE [ultimoreg] SET [ultimoregistrata] = @now WHERE (info = 'venerdi');";
                            using (SqlCommand cmd = new SqlCommand(qinfo, ConVar))
                            {
                                cmd.Parameters.Add("@now", SqlDbType.DateTime).Value = DateTime.Now;
                                try
                                {
                                    cmd.ExecuteNonQuery();
                                    Console.WriteLine("Update data");
                                }
                                catch (Exception eX) { Console.WriteLine($"Errore update: {eX.Message}"); }
                            }
                        }

                    }
                    else
                        Console.WriteLine("Non è ancora Venerdì");
                }
                else
                    Console.WriteLine("Mail già inviata oggi");
                #endregion

                // VERIFICA MAIL FATTA? → PROCEDI CON LOGIN
                LoginAccesso();

                // Se Non viene inserito nulla nel codice allora mostra un messaggio:
                if ((tBusr.Text == "") || (tBpwd.Text == ""))
                {
                    MessageBox.Show("ATTENZIONE! \nInserisci credenziali valide.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    if ((usr.Contains(tBusr.Text)) && (pwd.Contains(tBpwd.Text)))
                    {
                        Console.WriteLine("ACCESSO ACCONSENTITO");

                        // Avvio il 'void' di login per salvare i miei dati
                        LoggedUser();

                        // Apro Il Programma
                        Pages.DataBasePage DBPage = new Pages.DataBasePage();
                        // SE VIENE CHIUSA QUESTA NUOVA WinForm FERMO ANCHE IL PROGRAMMA
                        DBPage.FormClosed += (s, args) => this.Close();

                        DBPage.Show();
                        this.Hide();
                        //Nascondo il FormLoginView
                    }
                    else
                    {
                        MessageBox.Show("Credenziali errate\nControllare username o password.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        tBusr.Clear();
                        tBpwd.Clear();
                    }
                }
            }
        }
    }
}
