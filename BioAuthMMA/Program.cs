using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MinisterioMeioAmbiente.BioAuth.GUI
{
    // ====================================================================
    // 1. LÓGICA DE NEGÓCIOS, AUTENTICAÇÃO E BANCO DE DADOS (BACKEND)
    // ====================================================================
    
    public enum NivelAcesso 
    { 
        Nivel1_Publico = 1, 
        Nivel2_Diretores = 2, 
        Nivel3_Ministro = 3 
    }

    public class RelatorioAmbiental
    {
        public string Propriedade { get; set; }
        public string Agrotoxico { get; set; }
        public string Impacto { get; set; }
        public NivelAcesso NivelSigilo { get; set; }
    }

    public class Usuario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }
        public NivelAcesso NivelPermitido { get; set; }
        public string TemplateBiometrico { get; set; }
    }

    public class SistemaMMA
    {
        private List<Usuario> _usuarios;
        private List<RelatorioAmbiental> _relatorios;
        public Usuario UsuarioLogado { get; private set; }

        public SistemaMMA()
        {
            // Simulação da tabela de Usuários
            _usuarios = new List<Usuario>
            {
                new Usuario { Nome = "João (Cidadão)", Cargo = "Público", NivelPermitido = NivelAcesso.Nivel1_Publico, TemplateBiometrico = "" },
                new Usuario { Nome = "Dra. Silva", Cargo = "Diretora de Divisão", NivelPermitido = NivelAcesso.Nivel2_Diretores, TemplateBiometrico = "hash_valido" },
                new Usuario { Nome = "Ministro", Cargo = "Ministro", NivelPermitido = NivelAcesso.Nivel3_Ministro, TemplateBiometrico = "hash_valido" }
            };

            // Simulação da tabela de Propriedades Rurais (Dados Estratégicos)
            _relatorios = new List<RelatorioAmbiental>
            {
                new RelatorioAmbiental { Propriedade = "Fazenda Alfa", Agrotoxico = "Nenhum", Impacto = "Baixo", NivelSigilo = NivelAcesso.Nivel1_Publico },
                new RelatorioAmbiental { Propriedade = "Fazenda Beta", Agrotoxico = "DDT", Impacto = "Contaminação do Lençol Freático", NivelSigilo = NivelAcesso.Nivel2_Diretores },
                new RelatorioAmbiental { Propriedade = "Latifúndio Ômega", Agrotoxico = "Composto X", Impacto = "Desastre em Rios e Mares", NivelSigilo = NivelAcesso.Nivel3_Ministro }
            };
        }

        public List<string> ObterNomesUsuarios() => _usuarios.Select(u => u.Nome).ToList();

        // Motor de Autenticação
        public bool Autenticar(string nomeUsuario, string capturaBiometrica)
        {
            var user = _usuarios.FirstOrDefault(u => u.Nome == nomeUsuario);
            if (user == null) return false;

            // Nível 1 passa direto; Nível 2 e 3 exigem a biometria correta
            if (user.NivelPermitido == NivelAcesso.Nivel1_Publico || capturaBiometrica == user.TemplateBiometrico)
            {
                UsuarioLogado = user;
                return true;
            }
            return false;
        }

        // Filtro de Segurança Baseado no Nível de Acesso
        public List<RelatorioAmbiental> ObterRelatoriosPermitidos()
        {
            if (UsuarioLogado == null) return new List<RelatorioAmbiental>();
            
            // O usuário só recebe os dados cujo nível seja menor ou igual ao seu próprio nível
            return _relatorios.Where(r => (int)r.NivelSigilo <= (int)UsuarioLogado.NivelPermitido).ToList();
        }

        public void Logout() => UsuarioLogado = null;
    }

    // ====================================================================
    // 2. INTERFACE GRÁFICA DO USUÁRIO (FRONTEND)
    // ====================================================================
    
    public class FormPrincipal : Form
    {
        private SistemaMMA _sistema;
        private ComboBox _cbUsuarios;
        private Button _btnAutenticar;
        private DataGridView _gridRelatorios;
        private Label _lblStatus;
        private Label _lblInfoUsuario;
        private Button _btnSair;
        private Panel _painelLogin;
        private Panel _painelDados;

        public FormPrincipal()
        {
            _sistema = new SistemaMMA();
            ConfigurarJanela();
            InicializarComponentes();
        }

        private void ConfigurarJanela()
        {
            this.Text = "MMA - Controle de Acesso Biométrico e Estratégico";
            this.Size = new Size(650, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
        }

        private void InicializarComponentes()
        {
            // --- CONSTRUÇÃO DA TELA DE LOGIN ---
            _painelLogin = new Panel { Dock = DockStyle.Fill };
            
            Label lblTitulo = new Label { Text = "Selecione o Usuário (Simulação do terminal biométrico):", AutoSize = true, Location = new Point(50, 80), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            
            _cbUsuarios = new ComboBox { Location = new Point(50, 110), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            _cbUsuarios.DataSource = _sistema.ObterNomesUsuarios();

            _btnAutenticar = new Button { Text = "Ler Digital e Acessar", Location = new Point(50, 150), Width = 200, Height = 45, BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            _btnAutenticar.FlatAppearance.BorderSize = 0;
            _btnAutenticar.Click += BtnAutenticar_Click;

            _lblStatus = new Label { Location = new Point(50, 210), AutoSize = true, ForeColor = Color.Red, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            _painelLogin.Controls.Add(lblTitulo);
            _painelLogin.Controls.Add(_cbUsuarios);
            _painelLogin.Controls.Add(_btnAutenticar);
            _painelLogin.Controls.Add(_lblStatus);

            // --- CONSTRUÇÃO DA TELA DE DADOS (DASHBOARD) ---
            _painelDados = new Panel { Dock = DockStyle.Fill, Visible = false };

            _lblInfoUsuario = new Label { Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DarkSlateGray };
            
            _btnSair = new Button { Text = "Encerrar Sessão", Location = new Point(480, 15), Width = 120, Height = 35, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            _btnSair.FlatAppearance.BorderSize = 0;
            _btnSair.Click += BtnSair_Click;

            _gridRelatorios = new DataGridView 
            { 
                Location = new Point(20, 70), 
                Size = new Size(580, 300), 
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            _painelDados.Controls.Add(_lblInfoUsuario);
            _painelDados.Controls.Add(_btnSair);
            _painelDados.Controls.Add(_gridRelatorios);

            // Adiciona as telas à janela principal
            this.Controls.Add(_painelLogin);
            this.Controls.Add(_painelDados);
        }

        // --- EVENTOS DA INTERFACE ---

        private void BtnAutenticar_Click(object sender, EventArgs e)
        {
            string usuarioSelecionado = _cbUsuarios.SelectedItem.ToString();
            
            // Simulação do retorno do hardware biométrico
            // Em produção, isso seria substituído por: string captura = SDKBiometria.LerDedo();
            string capturaSimulada = "hash_valido"; 

            if (_sistema.Autenticar(usuarioSelecionado, capturaSimulada))
            {
                _lblStatus.Text = "";
                MostrarDashboard();
            }
            else
            {
                _lblStatus.Text = "ACESSO NEGADO! A digital não corresponde ao usuário.";
            }
        }

        private void MostrarDashboard()
        {
            _painelLogin.Visible = false;
            _painelDados.Visible = true;

            _lblInfoUsuario.Text = $"Autenticado: {_sistema.UsuarioLogado.Nome}\nCargo: {_sistema.UsuarioLogado.Cargo} (Nível {(int)_sistema.UsuarioLogado.NivelPermitido})";
            
            // Carrega apenas os dados que o usuário tem permissão para ver
            _gridRelatorios.DataSource = _sistema.ObterRelatoriosPermitidos();
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            _sistema.Logout();
            _painelDados.Visible = false;
            _painelLogin.Visible = true;
            _gridRelatorios.DataSource = null;
        }
    }

    // ====================================================================
    // 3. INICIALIZAÇÃO DA APLICAÇÃO
    // ====================================================================
    
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Inicia o formulário principal que construímos via código
            Application.Run(new FormPrincipal());
        }
    }
}