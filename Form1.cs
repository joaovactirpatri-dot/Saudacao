using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Saudação
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Inicializa todos os componentes da interface do formulário.
            // É aqui que a tela é montada antes de aparecer para o usuário.
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Evento disparado quando o label é clicado.
            // Não há nenhuma ação configurada para esse clique.
        }

        private void btnBotao_Click(object sender, EventArgs e)
        {
            // Este evento é executado quando o botão é clicado.

            // Exibe uma mensagem de saudação usando o nome digitado no campo de texto.

            MessageBox.Show("Olá, seja muito bem vindo, " + txtNome.Text);
        }
    }
}
