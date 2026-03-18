using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_Forms
{
    public partial class Form1 : Form
    {
        List<Pessoa> pessoas = new List<Pessoa>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCriar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == string.Empty || txtNome.Text.Trim() == "")
            {
                MessageBox.Show("Digite um nome válido.");
                txtNome.Focus();
                return;
            }

            
            Pessoa p = new Pessoa(txtNome.Text);
            pessoas.Add(p);
            MessageBox.Show("Pessoa criada com sucesso.");
            txtNome.Clear();

            RefreshGrid();

        }

        private void RefreshGrid()
        {
            btnEditar.Enabled = false;
            btnDeletar.Enabled = false;
            dtLista.DataSource = null;
            dtLista.DataSource = pessoas;
        }

        private void dtLista_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dtLista.SelectedRows.Count == 1)
            {
                Pessoa pessoaSelecionada = dtLista.SelectedRows[0].DataBoundItem as Pessoa;

                txtNome.Text = pessoaSelecionada.Nome;

                btnEditar.Enabled = true;
                btnDeletar.Enabled = true;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            
            if (dtLista.SelectedRows.Count == 1)
            {
                Pessoa pessoaSelecionada = dtLista.SelectedRows[0].DataBoundItem as Pessoa;

                pessoaSelecionada.UpdatePessoa(txtNome.Text);
                MessageBox.Show("Pessoa editada com sucesso.");
                txtNome.Clear();
                RefreshGrid();
            }
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza que deseja deletar?", "Confimação", MessageBoxButtons.YesNo) == DialogResult.No) return;
            
            if (dtLista.SelectedRows.Count == 1)
            {
                Pessoa pessoaSelecionada = dtLista.SelectedRows[0].DataBoundItem as Pessoa;

                pessoaSelecionada.UpdatePessoa(txtNome.Text);
                txtNome.Text = pessoaSelecionada.Nome;
                pessoas.Remove(pessoaSelecionada);
                txtNome.Clear();
                RefreshGrid();
            }
        }
    }
}
