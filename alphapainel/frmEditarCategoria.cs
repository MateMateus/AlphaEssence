using System.Windows.Forms;
using alphapainel.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace alphapainel
{
    public partial class frmEditarCategoria : Form
    {
        private int? _categoryId;
        private string? _base64Image = null;

        public frmEditarCategoria(int? categoryId = null)
        {
            InitializeComponent();
            _categoryId = categoryId;

            if (_categoryId.HasValue)
            {
                this.lblTitulo.Text = "Editar Categoria";
                CarregarDados();
            }
            else
            {
                this.lblTitulo.Text = "Nova Categoria";
            }

            this.btnSelecionarImagem.Click += BtnSelecionarImagem_Click;
            this.btnSalvar.Click += BtnSalvar_Click;
            this.btnCancelar.Click += (s, e) => this.Close();
        }

        private async void CarregarDados()
        {
            try
            {
                var cat = await ApiService.GetAsync<Categoria>($"categorias/{_categoryId}");

                if (cat != null)
                {
                    txtNome.Text = cat.Nome;
                    
                    if (!string.IsNullOrEmpty(cat.Imagem))
                    {
                        _base64Image = cat.Imagem;
                        picImagem.Image = Base64ToImage(_base64Image);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categoria: " + ex.Message);
            }
        }

        private void BtnSelecionarImagem_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] imageBytes = File.ReadAllBytes(ofd.FileName);
                        _base64Image = Convert.ToBase64String(imageBytes);
                        
                        using (MemoryStream ms = new MemoryStream(imageBytes))
                        {
                            picImagem.Image = Image.FromStream(ms);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao carregar imagem: " + ex.Message);
                    }
                }
            }
        }

        private async void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Por favor, insira o nome da categoria.");
                return;
            }

            try
            {
                var cat = new Categoria
                {
                    Id = _categoryId ?? 0,
                    Nome = txtNome.Text,
                    Imagem = _base64Image ?? string.Empty
                };

                if (_categoryId.HasValue)
                {
                    await ApiService.PutAsync($"categorias/{_categoryId}", cat);
                }
                else
                {
                    await ApiService.PostAsync<Categoria>("categorias", cat);
                }

                MessageBox.Show("Categoria salva com sucesso!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar categoria: " + ex.Message);
            }
        }

        private Image? Base64ToImage(string base64String)
        {
            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64String);
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    return Image.FromStream(ms);
                }
            }
            catch
            {
                return null;
            }
        }
    }
}

