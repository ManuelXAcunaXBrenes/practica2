
namespace practica2
{


    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btn_login_Click(object sender, EventArgs e)
        {
            string usuario;
            string pass;
            string pais;

            procedimiento1 procedimiento = new procedimiento1();

            usuario = txt_name.Text;
            pass = txt_password.Text;
            pais = cmb_country.Text;
            {


                if (string.IsNullOrEmpty(txt_name.Text) || string.IsNullOrEmpty(txt_password.Text) || string.IsNullOrEmpty(cmb_country.Text))
                {
                    MessageBox.Show(" POR FAVOR COMPLETO TODOS LOS ESPACIOS ");
                }//FIN DE LA COMPROBACION DE VACIOS

                else
                {

                    if (usuario == "MACUNA" && pass == "M123")
                    {
                        cmb_country.SelectedIndex = 0;
                        this.Hide();
                        principal principal = new principal();
                        principal.Show();
                        


                    }
                    else
                    {

                        MessageBox.Show(" DATOS INCORRESCTOS ");


                    }

                }
            }
        }// FIN DEL BOTON LOGIN

       
    }
}
