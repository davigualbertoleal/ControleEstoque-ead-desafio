using System;
using System.Collections.Generic;
using System.Linq; // Obrigatório para a Etapa 2
using System.Windows.Forms;

namespace ControleEstoque
{
    public partial class Form1 : Form
    {
        // Etapa 2: A List<Produto> que serve como Banco de Dados em memória
        private List<Produto> bancoDeDadosMemoria = new List<Produto>();

        public Form1()
        {
            InitializeComponent();
        }

        // Botão Adicionar (Com as validações da Etapa 3)
        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = txtNome.Text;

                // Validação: Tenta converter, se não der, cai no Catch e não quebra o sistema
                decimal preco = decimal.Parse(txtPreco.Text);
                int quantidade = int.Parse(txtQuantidade.Text);
                string tipo = cmbTipo.Text;

                Produto novoProduto;

                // Instancia dependendo da escolha (Polimorfismo)
                if (tipo == "Hardware")
                {
                    novoProduto = new Hardware { Nome = nome, Preco = preco, 
                                                Quantidade = quantidade, GarantiaMeses = 12 };
                }
                else
                {
                    novoProduto = new Software { Nome = nome, Preco = preco, 
                                                Quantidade = quantidade, LicencaMeses = 12 };
                }

                // Salva na lista
                bancoDeDadosMemoria.Add(novoProduto);
                AtualizarGrid();

                MessageBox.Show("Adicionado com sucesso!");
            }
            catch (FormatException)
            {
                // Resposta perfeita para o Diário de Bordo
                MessageBox.Show("Erro de Validação: Preço e Quantidade devem ser apenas números!", 
                                "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Etapa 2: Método de busca usando LINQ
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string termoBusca = txtBusca.Text.ToLower();

            // LINQ em ação: Filtra pelo nome
            var resultado = bancoDeDadosMemoria
                .Where(p => p.Nome.ToLower().Contains(termoBusca))
                .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = resultado;
        }

        private void AtualizarGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = bancoDeDadosMemoria;
        }

        // Etapa 3: Desafio Prático (Clicar no DataGrid e mostrar Depreciação)
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Pega o produto da linha clicada
                Produto produtoClicado = (Produto)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                // Chama o método polimórfico
                decimal valorDepreciado = produtoClicado.CalcularDepreciacao();

                MessageBox.Show($"O produto {produtoClicado.Nome} custava R$ {produtoClicado.Preco}\nValor depreciado: R$ {valorDepreciado}",
                                "Cálculo de Depreciação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}