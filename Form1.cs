using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CONEXION
{
    public partial class Form1 : Form
    {
        int cero = 0;
        public Form1()
        {
            InitializeComponent();
            // txb_Nombre.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //txb_Nombre.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            TxtFiltrar.AutoCompleteSource = AutoCompleteSource.CustomSource;
            TxtFiltrar.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

        }
       private string cadena = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|BASE.accdb";
        private OleDbConnection CN;
        private OleDbCommand COMANDO;
       private OleDbDataAdapter adaptador;

       // private OleDbConnection CN = new OleDbConnection(cadena);
        private void Conectar()
        {
            CN = new OleDbConnection(cadena);
            CN.Open();
        }
        private void Desconectar()
        {
         CN = new OleDbConnection(cadena);  
            CN.Close();
            CN.Dispose();
        }
        //List<Class1> lista = new List<Class1>();
        #region.metodos
        void reloj()
        {
            Timer timer = new Timer();
            timer.Tick += new EventHandler(hora);
            timer.Interval = 1000;
            timer.Start();
        }
        void NoNumeros(KeyPressEventArgs e)
        {

            if (Char.IsNumber(e.KeyChar))
            {
                e.Handled = true;

            }
            else
            {
                e.Handled = false;
            }
        }
        void letras(KeyPressEventArgs e)
        {

            if (Char.IsLower(e.KeyChar))
            {
                e.Handled = true;

            }
            else
            {
                e.Handled = false;
            }
        }
        bool Bja()
        {

            if (chkBaja.Checked == true)
            {
              
                return  true;

            }
            else
            {
                return 
                    false;

            }
        }
         void Baja()
        {

            if (chkBaja.Checked == true)
            {
                label1.Text="true";

            }
            else
            {
                
                    label1.Text="false";

            }
        }
        void Uno() 
        {
            try
            {
               CN= new OleDbConnection(cadena);
               Conectar();
                //string query = "SELECT ALL FROM TABLA1";
               //Comando = new OleDbCommand(query,CN);
               // Comando.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                MessageBox.Show("hubo un error a la hora de conectar",ex.Message);
            }
            finally 
            {
            Desconectar();
            }
            
        }
        void ClickEditar()
        {
            DataTable dt = editar();
            DTGV1.DataSource = dt;
            limpiar();
            carga();
        }

        void ClickAgregar()
        {
            DataTable dt = AgregarDATOS();
            DTGV1.DataSource = dt;
            limpiar();
            carga();
        }
        void ClickFiltrar()
        {
            if (TxtFiltrar.Text != "" && TxtApellido.Text != "")
            {
                DataTable dt0 = FiltrarCompleto();

                DTGV1.DataSource = dt0;
            }
            if (TxtApellido.Text == "")
            { //que traiga solo por nombre y baja
                DataTable dt1 = FiltrarPorNombre();
                DTGV1.DataSource = dt1;
            }
            if (TxtFiltrar.Text == "")
            {
                DataTable dt2 = FiltrarPorApellido();
                DTGV1.DataSource = dt2;
                //que traiga solo por apellido o baja 
            }
            limpiar();
        }
        void ClickDarDeBaja()
        {
            DataTable dt = DarBaja();
            DTGV1.DataSource = dt;
            carga();
        }
        void ClickDarDeAlta()
        {
            DataTable dt = DarAlta();
            DTGV1.DataSource = dt;
            carga();
        }
        void HabilitarDatagrid()
        {
            DTGV1.Enabled = true;
        }
        void DesabilitarDatagrid()
        { 
            DTGV1.Enabled = false;
        }

        void DesabilitarBtnes()
        {
            BtnEditar.Enabled = false;
            btnAgregar.Enabled = false;
            BtnAlta.Enabled = false;
            BtnEliminar.Enabled = false;
            BtnFiltrar.Enabled = false;
        }
        void HabilitarCancelar()
        {
            BtnCancelar.Enabled = true;
            BtnCancelar.Visible = true;
        }
        public void hora(object sender, EventArgs e)
        {
            LblTiempo.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        void HabilitarBtnes()
        {
            BtnEditar.Enabled = true;
            btnAgregar.Enabled = true;
            BtnAlta.Enabled = true;
            BtnEliminar.Enabled = true;
            BtnFiltrar.Enabled = true;

            btnAgregar.Text = "AGREGAR";
            BtnAlta.Text = "ALTA";
            BtnEditar.Text = "EDITAR";
            BtnEliminar.Text = "BAJA";
            BtnFiltrar.Text = "BUSCAR";
        }
        #endregion

        

        #region.cargas
        public DataTable CargaDatos()
        {


            DataTable dt = new DataTable();
            string query = "SELECT * FROM TABLA1";
            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query, CN);
          adaptador = new OleDbDataAdapter(COMANDO);

            Conectar();
            adaptador.Fill(dt);
            Desconectar();
            return dt;
        }
        public DataTable CargaNombres()
        {


            DataTable dt = new DataTable();
            string query = "SELECT Nombre FROM TABLA1";
            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query, CN);
            adaptador = new OleDbDataAdapter(COMANDO);

            Conectar();
            adaptador.Fill(dt);
            Desconectar();
            return dt;
        }
        public DataTable CargaApellido()
        {


            DataTable dtA = new DataTable();
            string query = "SELECT Apellido FROM TABLA1";
            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query, CN);
            adaptador = new OleDbDataAdapter(COMANDO);

            Conectar();
            adaptador.Fill(dtA);
            Desconectar();
            return dtA;
        }
        #endregion
        #region.sugerencias
        void carga()
        {
            DataTable dt = CargaDatos();
            DataTable dt2 = CargaNombres();
            DataTable dt3 = CargaApellido();
            DTGV1.DataSource = dt;
            //CmbNombre.DisplayMember = "Nombre"; // nombre de la columna
            //CmbNombre.ValueMember = "Id";
            //CmbNombre.DataSource = dt2;

            

            //CmbApellido.DisplayMember = "Apellido"; // nombre de la columna
            //CmbApellido.ValueMember = "Id";
            //CmbApellido.DataSource = dt3;

            //CmbApellido.Text = "";
            //CmbNombre.Text = "";
        }

        void CargaTxt()
        {
            
            DataTable dt = CargaDatos();
            DataTable dt2 = CargaNombres();
            DataTable dt3 = CargaApellido();

            DTGV1.DataSource = dt;

            // === TextBox con autocompletado de Nombres ===
            AutoCompleteStringCollection listaNombres = new AutoCompleteStringCollection();

            foreach (DataRow row in dt2.Rows)
            {
                listaNombres.Add(row["Nombre"].ToString());
            }

            TxtFiltrar.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            TxtFiltrar.AutoCompleteSource = AutoCompleteSource.CustomSource;
            TxtFiltrar.AutoCompleteCustomSource = listaNombres;

            // === TextBox con autocompletado de Apellidos ===
            AutoCompleteStringCollection listaApellidos = new AutoCompleteStringCollection();

            foreach (DataRow row in dt3.Rows)
            {
                listaApellidos.Add(row["Apellido"].ToString());
            }

            TxtApellido.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            TxtApellido.AutoCompleteSource = AutoCompleteSource.CustomSource;
            TxtApellido.AutoCompleteCustomSource = listaApellidos;

            // Limpiar texto inicial
            TxtFiltrar.Text = "";
            TxtApellido.Text = "";
        }

        #endregion
        #region.abm
        public DataTable editar()
        {
            int id = Convert.ToInt32(TxtId.Text);
            string Nombre = TxtFiltrar.Text;
            string Apellido = TxtApellido.Text;
            bool baja= Bja();
           

          
            string query = "UPDATE TABLA1 SET NOMBRE=(?),APELLIDO=(?),BAJA=(?) WHERE ID=" + id;
            //string query2 = "iNSERT INTO RECORDATORIOS(NOMBRE,IMPORTANCIA,FECHA,HORA) VALUES (?,?,?,?)";
            DataTable dt2 = new DataTable();
            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query, CN);
            COMANDO.Parameters.AddWithValue("?", Nombre);
            COMANDO.Parameters.AddWithValue("?", Apellido);
            COMANDO.Parameters.AddWithValue("?", baja);
     
         

            adaptador = new OleDbDataAdapter(COMANDO);

            try
            {

                Conectar();
                adaptador.Fill(dt2);
                return dt2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("hubo un error al cargar datos", ex.Message);
            }
            finally
            {
                Desconectar();
            }

            return dt2;

        }
        public DataTable DarBaja()
        {
            int id = Convert.ToInt32(TxtId.Text);

            bool BAJA = true;


            string query = "UPDATE TABLA1 SET BAJA=(?) WHERE ID=" + id;
            //string query2 = "iNSERT INTO RECORDATORIOS(NOMBRE,IMPORTANCIA,FECHA,HORA) VALUES (?,?,?,?)";
            DataTable dt2 = new DataTable();
            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query, CN);
   
            COMANDO.Parameters.AddWithValue("?", BAJA);

            adaptador = new OleDbDataAdapter(COMANDO);

            try
            {

                Conectar();
                adaptador.Fill(dt2);
                return dt2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("hubo un error al cargar datos", ex.Message);
            }
            finally
            {
                Desconectar();
            }

            return dt2;

        }

        public DataTable DarAlta()
        {
            int id = Convert.ToInt32(TxtId.Text);

            bool BAJA = false;


            string query = "UPDATE TABLA1 SET BAJA=(?) WHERE ID=" + id;
            //string query2 = "iNSERT INTO RECORDATORIOS(NOMBRE,IMPORTANCIA,FECHA,HORA) VALUES (?,?,?,?)";
            DataTable dt2 = new DataTable();
            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query, CN);

            COMANDO.Parameters.AddWithValue("?", BAJA);

            adaptador = new OleDbDataAdapter(COMANDO);

            try
            {

                Conectar();
                adaptador.Fill(dt2);
                return dt2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("hubo un error al cargar datos", ex.Message);
            }
            finally
            {
                Desconectar();
            }

            return dt2;

        }
        public DataTable AgregarDATOS()
        {

            string Nombre = TxtFiltrar.Text;
            string Apellido = TxtApellido.Text;
            bool baja = Bja();

            string query = "iNSERT INTO TABLA1(NOMBRE,APELLIDO,BAJA) VALUES (?,?,?)";
            //string query2 = "iNSERT INTO RECORDATORIOS(NOMBRE,IMPORTANCIA,FECHA,HORA) VALUES (?,?,?,?)";
            DataTable dt2 = new DataTable();
            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query, CN);
            COMANDO.Parameters.AddWithValue("?", Nombre);
            COMANDO.Parameters.AddWithValue("?", Apellido);
            COMANDO.Parameters.AddWithValue ("?", baja);

            adaptador = new OleDbDataAdapter(COMANDO);

            try
            {

                Conectar();
                adaptador.Fill(dt2);
                return dt2;
            }
            catch (Exception ex)
            {
                MessageBox.Show("hubo un error al cargar datos", ex.Message);
            }
            finally
            {
                Desconectar();
            }

            return dt2;

        }
        #endregion
        #region.filtros
        public DataTable queryBaja()
        {

            //string Nombre = CmbNombre.Text;    //TxtFiltrar.Text;//txtnombre
            bool baja = Bja();
            //lblName.Text = Nombre;
            //string apellido = CmbApellido.Text;//TxtApellido.Text;

            DataTable dt = new DataTable();
            //string query1 = "SELECT * FROM TABLA1 WHERE NOMBRE LIKE '%" + Nombre + "%' AND APELLIDO LIKE '%" + apellido + "%' AND BAJA = " + baja + "  ";
            string query1 = "SELECT * FROM TABLA1 WHERE BAJA LIKE '%" + baja + "%'";
            //string SuperQuery= query1+ "\n" + query2;  ---no funciona

            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query1, CN);
            adaptador = new OleDbDataAdapter(COMANDO);
            // COMANDO.Parameters.AddWithValue("?",Nombre); POR EL MOMENTO NO ES NECESARIO

            Conectar();
            adaptador.Fill(dt);
            Desconectar();
            return dt;
        }

        public DataTable FiltrarPorApellido()
        {

            //string Nombre = CmbNombre.Text;    //TxtFiltrar.Text;//txtnombre
            bool baja = Bja();
            //lblName.Text = Nombre;
            string apellido = TxtApellido.Text;

            DataTable dt = new DataTable();
           string query1 = "SELECT * FROM TABLA1 WHERE APELLIDO LIKE '%" + apellido + "%' AND BAJA = " + baja + "  ";
            //string query1 = "SELECT * FROM TABLA1 WHERE APELLIDO LIKE '%" + apellido + "%'";
            //string SuperQuery= query1+ "\n" + query2;  ---no funciona

            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query1, CN);
            adaptador = new OleDbDataAdapter(COMANDO);
            // COMANDO.Parameters.AddWithValue("?",Nombre); POR EL MOMENTO NO ES NECESARIO

            Conectar();
            adaptador.Fill(dt);
            Desconectar();
            return dt;
        }
        public DataTable FiltrarCompleto()
        {

            string Nombre = TxtFiltrar.Text;    //TxtFiltrar.Text;//txtnombre
            bool baja = Bja();
            //lblName.Text = Nombre;
            string apellido = TxtApellido.Text;//TxtApellido.Text;

            DataTable dt = new DataTable();

           string query1 = "SELECT * FROM TABLA1 WHERE NOMBRE LIKE '%" + Nombre + "%' AND APELLIDO LIKE '%" + apellido + "%' AND BAJA = " + baja + "  ";
            //string query1 = "SELECT * FROM TABLA1 WHERE NOMBRE LIKE '%" + Nombre + "%'";
            //string SuperQuery= query1+ "\n" + query2;  ---no funciona

            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query1, CN);
            adaptador = new OleDbDataAdapter(COMANDO);
           // COMANDO.Parameters.AddWithValue("?",Nombre); POR EL MOMENTO NO ES NECESARIO

            Conectar();
            adaptador.Fill(dt);
            Desconectar();
            return dt;
        }
        public DataTable FiltrarPorNombre()
        {

            string Nombre = TxtFiltrar.Text;    //TxtFiltrar.Text;//txtnombre
            bool baja = Bja();
            //lblName.Text = Nombre;
            string apellido = TxtApellido.Text;//TxtApellido.Text;

            DataTable dt = new DataTable();

            string query1 = "SELECT * FROM TABLA1 WHERE NOMBRE LIKE '%" + Nombre + "%'  AND BAJA = " + baja + "  ";
            //string query1 = "SELECT * FROM TABLA1 WHERE NOMBRE LIKE '%" + Nombre + "%'";
            //string SuperQuery= query1+ "\n" + query2;  ---no funciona

            CN = new OleDbConnection(cadena);
            COMANDO = new OleDbCommand(query1, CN);
            adaptador = new OleDbDataAdapter(COMANDO);
            // COMANDO.Parameters.AddWithValue("?",Nombre); POR EL MOMENTO NO ES NECESARIO

            Conectar();
            adaptador.Fill(dt);
            Desconectar();
            return dt;
        }
        #endregion


        void Lector()
        {
            try
            {
                OleDbConnection CN = new OleDbConnection(cadena);
                
                string query = "SELECT ALL FROM TABLA1";
                OleDbCommand comando = new OleDbCommand(query, CN);
               
                OleDbDataReader Reader= comando.ExecuteReader();
                Conectar();

                while (Reader.Read())
                {
                   // lista.Add(Reader["Id"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("hubo un error a la hora de conectar", ex.Message);
            }
            finally
            {
                Desconectar();
            }

        }
      


        private void Form1_Load(object sender, EventArgs e)
        {
            //BackColor = Color.Beige;

            reloj();
            
            CargaTxt();
        
        
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {

            carga();
          
        }

        private void btnNull_Click(object sender, EventArgs e)
        {
            DTGV1.DataSource=null;
            limpiar();
        }

        private void BtnFiltrar_Click(object sender, EventArgs e)
        {
            ClickFiltrar();
            /*
            if (BtnFiltrar.Text == "BUSCAR")
            {//ESTO ES BUSCAR
                lblEstas.Text = "MODO BUSCAR";
                BtnFiltrar.Text = "CONFIRMAR";
                //poner msgbox
                HabilitarDatagrid();
                DesabilitarBtnes();
                BtnFiltrar.Enabled = true;
                HabilitarCancelar();
            }
            else
            {
                DialogResult a = MessageBox.Show("¿BUSCAR USUARIOS?", "CONFIRMAR", MessageBoxButtons.OKCancel);
                if (a == DialogResult.Cancel) { return; }
                //ESTO CONFIRMAR
                //msgbox
                ClickFiltrar();
                //DesabilitarDatagrid();
                //HabilitarBtnes();
                //BtnCancelar.Enabled = false;
            }
            */
        }

        private void chkBaja_CheckedChanged(object sender, EventArgs e)
        {
            //Baja();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ClickAgregar();
            /*
            if (btnAgregar.Text=="AGREGAR")
            {//ESTO ES EDITAR
                lblEstas.Text = "MODO AGREGAR";
                btnAgregar.Text = "CONFIRMAR";
                //poner msgbox
                HabilitarDatagrid();
                DesabilitarBtnes();
                btnAgregar.Enabled = true;
                HabilitarCancelar();
            }
            else
            {
                //ESTO CONFIRMAR
               
                DialogResult a = MessageBox.Show("¿ESTAS SEGURO DE QUE QUIERES AGREGAR UN USUARIO?", "CONFIRMAR", MessageBoxButtons.OKCancel);
                if (a == DialogResult.Cancel) { return; }
                //msgbox
                ClickAgregar();
                //DesabilitarDatagrid();
                //HabilitarBtnes();
                //BtnCancelar.Enabled = false;
                }
            */
        }

        private void CmbNombre_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            ClickEditar();
            /*
            lblEstas.Text = "MODO EDITAR";
             //const Inicial = BtnEditar.Location;
            //label6.Text = Inicial.ToString();

            if (BtnEditar.Text == "EDITAR")
            {//ESTO ES EDITAR


                BtnEditar.Text = "CONFIRMAR";
                //poner msgbox
                HabilitarDatagrid();
                DesabilitarBtnes();
                BtnEditar.Enabled = true;
                HabilitarCancelar();
                
               //ya fue muy alpedo hacer esto BtnEditar.Location = new (317,129);

            }
            else
            {
                //ESTO CONFIRMAR
                DialogResult a = MessageBox.Show("¿ESTAS SEGURO DE QUE QUIERES EDITAR USUARIO?", "CONFIRMAR", MessageBoxButtons.OKCancel);
                if (a == DialogResult.Cancel) { return; }
                //msgbox
                ClickEditar();
                //DesabilitarDatagrid();
                //HabilitarBtnes();
                //BtnCancelar.Enabled=false;
                

                BtnEditar.Text = "EDITAR";
               // BtnEditar.Location =  Devolver();
            }
            */
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            ClickDarDeBaja();
            /*
            if (BtnEliminar.Text == "BAJA")
            {//ESTO Es DAR DE BAJA
                lblEstas.Text = "MODO DAR DE BAJA";
                BtnEliminar.Text = "CONFIRMAR";
                //poner msgbox
                HabilitarDatagrid();
                DesabilitarBtnes();
                BtnEliminar.Enabled = true;
                HabilitarCancelar();
            }
            else
            {
                //ESTO CONFIRMAR

                DialogResult a = MessageBox.Show(
                "¿ESTAS SEGURO DE QUE QUIERES DAR DE BAJA USUARIO?",
                "CONFIRMAR",
                MessageBoxButtons.OKCancel);

                if (a == DialogResult.Cancel) 
                {

                return;
                }
                //msgbox
                ClickDarDeBaja();
               // DesabilitarDatagrid();
                //HabilitarBtnes();
                //BtnCancelar.Enabled = false;
            }
            */

        }

        private void BtnApellido_Click(object sender, EventArgs e)
        {
            //DataTable dt = queryApellido();

           // DTGV1.DataSource = dt;
        }

        private void BtnBaja_Click(object sender, EventArgs e)
        {
            //DataTable dt = queryBaja();

            //DTGV1.DataSource = dt;
        }

        private void DTGV1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cero = e.RowIndex;// contiene el indice de la fila selecionada
            int c = e.ColumnIndex;// contiene el indice de la columna selecionada

            if (cero != -1)//solo hago que aparezca la descripcion si la fila es mayor a -1 //y una columna que exista osea mayor a 0// no funcio no
            {
                var valor3 = DTGV1.Rows[cero].Cells[3].Value;//BOOL
                var valor2 = DTGV1.Rows[cero].Cells[2].Value;
                var valor1 = DTGV1.Rows[cero].Cells[1].Value;//nombre
                var valor0 = DTGV1.Rows[cero].Cells[0].Value; // ID en columna 0
                if (valor0 != null)
                {
                    TxtId.Text = valor0.ToString(); // Lo convierte a texto 
                    TxtFiltrar.Text = valor1.ToString();
                    TxtApellido.Text = valor2.ToString();
                  var boleano0 = valor3.ToString();
                    
                    //maldito var con bool perdi 30 minutos de mi vida
                    bool boleano1;

                    bool valor10 = bool.TryParse( boleano0 , out boleano1 );
                    
                    chkBaja.Checked = boleano1;
                }
              
            }
        }
        void limpiar()
        {
            TxtApellido.Text = "";
            TxtFiltrar.Text = "";
            TxtId.Text = "";
            chkBaja.Checked= false;
        }

        private void BtnAlta_Click(object sender, EventArgs e)
        {
            ClickDarDeAlta();
            /*
            if (BtnAlta.Text == "ALTA")
            {//ESTO Es DAR DE ALTA
                lblEstas.Text = "MODO DAR DE ALTA";
                BtnAlta.Text = "CONFIRMAR";
                 HabilitarDatagrid();
                DesabilitarBtnes();
                BtnAlta.Enabled = true;
                HabilitarCancelar();
            }
            else
            {
                //ESTO CONFIRMAR
                //msgbox
                DialogResult a = MessageBox.Show("¿ESTAS SEGURO DE QUE QUERES DAR DE ALTA USUARIO?", "CONFIRMAR", MessageBoxButtons.OKCancel);
                if (a == DialogResult.Cancel) { return; }

                ClickDarDeAlta();
                // DesabilitarDatagrid();
                // HabilitarBtnes();
                //BtnCancelar.Enabled = false;
            }
            */
        }

        private void TxtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void CmbApellido_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            lblEstas.Text = "TP Final Algoritmos2";
            DesabilitarDatagrid();
            HabilitarBtnes();
            BtnCancelar.Enabled= false;
            BtnCancelar.Visible= false;

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Gracias captura de pantalla de como lo hace el profe
            DialogResult a = MessageBox.Show(
                "¿ESTAS SEGURO DE QUE QUERES CERRAR?",
                "CERRAR",
                MessageBoxButtons.OKCancel);
            if (a == DialogResult.Cancel) 
            {
            e.Cancel = true;
            }
            
        }

        private void TxtFiltrar_KeyPress(object sender, KeyPressEventArgs e)
        {
               // alfanumerico(e);
                //Nocontrol(e); no hace lo que pense
                NoNumeros(e);
                letras(e);
        }

        private void TxtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            NoNumeros(e);
            letras(e);
        }

        private void TxtFiltrar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
