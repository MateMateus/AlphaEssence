using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmEditarProduto : Form
    {
        private int _productId;

        public frmEditarProduto(int productId)
        {
            InitializeComponent();
            _productId = productId;
            CarregarCategorias();
            CarregarDadosProduto();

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

        private async void CarregarDadosProduto()
        {
            try
            {
                var p = await ApiService.GetAsync<Produto>($"produtos/{_productId}");

                if (p != null)
                {
                    txtNome.Text = p.Nome;
                    txtPreco.Text = p.Preco.ToString("F2");
                    txtEstoque.Text = p.Estoque.ToString();
                    
                    // Selecionar categoria pelo nome
                    for (int i = 0; i < cmbCategoria.Items.Count; i++)
                    {
                        if (cmbCategoria.Items[i] is Categoria cat && cat.Nome == p.Categoria)
                        {
                            cmbCategoria.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Produto não encontrado.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados do produto: " + ex.Message);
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
                    Id = _productId,
                    Nome = txtNome.Text,
                    Categoria = cmbCategoria.Text,
                    Preco = decimal.Parse(txtPreco.Text.Replace(",", "."), System.Globalization.CultureInfo.InvariantCulture),
                    Estoque = int.TryParse(txtEstoque.Text, out var est) ? est : 0
                };

                await ApiService.PutAsync($"produtos/{_productId}", p);

                MessageBox.Show("Produto atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

