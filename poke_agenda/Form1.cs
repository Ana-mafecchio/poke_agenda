using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace poke_agenda
{
    public partial class FmCadastroPokemon : Form
    {
        public FmCadastroPokemon()
        {
            InitializeComponent();
        }
        private void fnLimparFormularios()

        {
            txtNome.Clear();

            cbTipo.SelectedIndex = -1; numNivel.Value = 1;

            txtNome.Focus();

        }
        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nomePokemon = txtNome.Text;

            string tipoPokemon = cbTipo.Text;

            string nivelPokemon = numNivel.Text;


            MessageBox.Show($"O Pokémon {nomePokemon} do tipo {tipoPokemon} foi cadastrado com o nível {nivelPokemon}.",

                "Mensagem de Aviso");


            fnLimparFormularios();
        }
       

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string nomePokemon = txtNome.Text;

            string tipoPokemon = cbTipo.Text;

            string nivelPokemon = numNivel.Text;


            MessageBox.Show($"O Pokémon {nomePokemon} do tipo {tipoPokemon} foi cadastrado com o nível {nivelPokemon}.",

                "Mensagem de Aviso");


            fnLimparFormularios();
        }

        private void txtNivel_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNome.Clear();

            cbTipo.SelectedIndex = -1; 
            numNivel.Value = 1;

            txtNome.Focus();
        }
    }
}
