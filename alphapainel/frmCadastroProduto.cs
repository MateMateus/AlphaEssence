using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmCadastroProduto : Form
    {
        public frmCadastroProduto()
        {
            InitializeComponent();
            CarregarCategorias();

            this.btnSalvar.Click += BtnSalvar_Click;
            this.btnCancelar.Click += (s, e) => this.Close();
        }

        private async void CarregarCategorias()
        {
            try
            {
                var categorias = await ApiService.GetAsync<List<Categoria>>("categorias");

                cmbCategoria.DataSource = categorias;
                cmbCategoria.DisplayMember = "Nome";
                cmbCategoria.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias: " + ex.Message);
            }
        }

        private async void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || cmbCategoria.SelectedValue == null || string.IsNullOrWhiteSpace(txtPreco.Text))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var p = new Produto
                {
                    Nome = txtNome.Text,
                    Categoria = cmbCategoria.Text,
                    Preco = decimal.Parse(txtPreco.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture),
                    Estoque = int.TryParse(txtEstoque.Text, out var est) ? est : 0
                };

                await ApiService.PostAsync<Produto>("produtos", p);

                MessageBox.Show("Produto cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

