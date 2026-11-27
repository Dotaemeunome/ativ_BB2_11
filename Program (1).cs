using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoTransporte
{
    public class Veiculo
    {
        public int Numero { get; private set; }
        public int Capacidade { get; private set; }
        public int TotalPassageiros { get; private set; }

        public Veiculo(int numero, int capacidade)
        {
            if (numero <= 0)
                throw new ArgumentException("O número do veículo deve ser positivo.");
            if (capacidade <= 0)
                throw new ArgumentException("A capacidade deve ser positiva.");

            Numero = numero;
            Capacidade = capacidade;
            TotalPassageiros = 0;
        }

        public void RegistrarPassageiros(int quantidade)
        {
            if (quantidade < 0)
                throw new ArgumentException("A quantidade de passageiros não pode ser negativa.");

            TotalPassageiros += quantidade;
        }

        public void LimparHistorico()
        {
            TotalPassageiros = 0;
        }

        public override string ToString()
        {
            return string.Format("Van {0} | Capacidade: {1} passageiros | Transportados na jornada: {2}",
                Numero, Capacidade, TotalPassageiros);
        }
    }

    public class Viagem
    {
        public int Numero { get; private set; }
        public string Origem { get; private set; }
        public string Destino { get; private set; }
        public int NumeroVeiculo { get; private set; }
        public int QuantidadePassageiros { get; private set; }
        public DateTime DataHora { get; private set; }

        public Viagem(int numero, string origem, string destino, Veiculo veiculo, int passageiros)
        {
            Numero = numero;
            Origem = origem;
            Destino = destino;
            NumeroVeiculo = veiculo.Numero;
            QuantidadePassageiros = passageiros;
            DataHora = DateTime.Now;
        }

        public override string ToString()
        {
            return string.Format(
                "Viagem {0} | {1} -> {2} | Van {3} | Passageiros: {4} | {5}",
                Numero, Origem, Destino, NumeroVeiculo, QuantidadePassageiros,
                DataHora.ToString("dd/MM/yyyy HH:mm:ss"));
        }
    }

    public class Garagem
    {
        private readonly Stack<Veiculo> veiculos;

        public string Nome { get; private set; }
        public IReadOnlyCollection<Veiculo> Veiculos { get { return veiculos; } }

        public Garagem(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome da garagem não pode ficar vazio.");

            Nome = nome.Trim();
            veiculos = new Stack<Veiculo>();
        }

        public void Empilhar(Veiculo veiculo)
        {
            if (veiculo == null)
                throw new ArgumentNullException("veiculo");

            veiculos.Push(veiculo);
        }

        public Veiculo Retirar()
        {
            return veiculos.Count == 0 ? null : veiculos.Pop();
        }

        public int QuantidadeVeiculos()
        {
            return veiculos.Count;
        }

        public int PotencialTransporte()
        {
            return veiculos.Sum(v => v.Capacidade);
        }
    }

    public class SistemaTransporte
    {
        private readonly List<Veiculo> veiculos;
        private readonly List<Garagem> garagens;
        private readonly List<Viagem> viagens;
        private int proximaViagem;

        public bool JornadaIniciada { get; private set; }
        public IReadOnlyList<Veiculo> Veiculos { get { return veiculos.AsReadOnly(); } }
        public IReadOnlyList<Garagem> Garagens { get { return garagens.AsReadOnly(); } }
        public IReadOnlyList<Viagem> Viagens { get { return viagens.AsReadOnly(); } }

        public SistemaTransporte()
        {
            veiculos = new List<Veiculo>();
            garagens = new List<Garagem>();
            viagens = new List<Viagem>();
            proximaViagem = 1;
            JornadaIniciada = false;
        }

        public bool AdicionarVeiculo(Veiculo veiculo)
        {
            if (JornadaIniciada || veiculo == null || veiculos.Any(v => v.Numero == veiculo.Numero))
                return false;

            veiculos.Add(veiculo);
            return true;
        }

        public bool AdicionarGaragem(Garagem garagem)
        {
            if (JornadaIniciada || garagem == null ||
                garagens.Any(g => g.Nome.Equals(garagem.Nome, StringComparison.OrdinalIgnoreCase)))
                return false;

            garagens.Add(garagem);
            return true;
        }

        public bool IniciarJornada()
        {
            if (JornadaIniciada || garagens.Count < 2 || veiculos.Count == 0)
                return false;

            // A distribuição é feita alternadamente entre as garagens cadastradas.
            // Para duas garagens, o resultado é: garagem 1, garagem 2, garagem 1...
            int indiceGaragem = 0;
            foreach (Garagem garagem in garagens)
            {
                while (garagem.QuantidadeVeiculos() > 0)
                    garagem.Retirar();
            }

            foreach (Veiculo veiculo in veiculos)
            {
                garagens[indiceGaragem].Empilhar(veiculo);
                indiceGaragem = (indiceGaragem + 1) % garagens.Count;
            }

            viagens.Clear();
            foreach (Veiculo veiculo in veiculos)
                veiculo.LimparHistorico();

            JornadaIniciada = true;
            return true;
        }

        public List<string> EncerrarJornada()
        {
            if (!JornadaIniciada)
                return null;

            List<string> relatorio = new List<string>();
            relatorio.Add("RELATÓRIO DE ENCERRAMENTO DA JORNADA");
            relatorio.Add("====================================");

            foreach (Veiculo veiculo in veiculos.OrderBy(v => v.Numero))
            {
                relatorio.Add(string.Format("Van {0}: {1} passageiros transportados",
                    veiculo.Numero, veiculo.TotalPassageiros));
            }

            relatorio.Add("Total de viagens: " + viagens.Count);
            relatorio.Add("Total de passageiros: " + viagens.Sum(v => v.QuantidadePassageiros));

            viagens.Clear();
            foreach (Garagem garagem in garagens)
            {
                while (garagem.QuantidadeVeiculos() > 0)
                    garagem.Retirar();
            }
            foreach (Veiculo veiculo in veiculos)
                veiculo.LimparHistorico();

            JornadaIniciada = false;
            return relatorio;
        }

        public Viagem LiberarViagem(string origem, string destino, int passageiros)
        {
            if (!JornadaIniciada)
                return null;
            if (string.IsNullOrWhiteSpace(origem) || string.IsNullOrWhiteSpace(destino) ||
                origem.Equals(destino, StringComparison.OrdinalIgnoreCase) || passageiros < 0)
                return null;

            Garagem garagemOrigem = BuscarGaragem(origem);
            Garagem garagemDestino = BuscarGaragem(destino);
            if (garagemOrigem == null || garagemDestino == null)
                return null;

            Veiculo veiculo = garagemOrigem.Retirar();
            if (veiculo == null)
                return null;
            if (passageiros > veiculo.Capacidade)
            {
                // Como a viagem não foi liberada, o veículo volta à posição original.
                garagemOrigem.Empilhar(veiculo);
                return null;
            }

            veiculo.RegistrarPassageiros(passageiros);
            Viagem viagem = new Viagem(proximaViagem++, origem, destino, veiculo, passageiros);
            viagens.Add(viagem);
            garagemDestino.Empilhar(veiculo);
            return viagem;
        }

        public Garagem BuscarGaragem(string nome)
        {
            return garagens.FirstOrDefault(g => g.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
        }

        public List<Viagem> BuscarViagens(string origem, string destino)
        {
            return viagens.Where(v =>
                v.Origem.Equals(origem, StringComparison.OrdinalIgnoreCase) &&
                v.Destino.Equals(destino, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public int QuantidadeViagens(string origem, string destino)
        {
            return BuscarViagens(origem, destino).Count;
        }

        public int QuantidadePassageiros(string origem, string destino)
        {
            return BuscarViagens(origem, destino).Sum(v => v.QuantidadePassageiros);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            SistemaTransporte sistema = new SistemaTransporte();
            int opcao;

            do
            {
                ExibirMenu(sistema);
                opcao = LerInteiro("Escolha uma opção: ");
                Console.WriteLine();

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Finalizando o programa...");
                        break;
                    case 1:
                        CadastrarVeiculo(sistema);
                        break;
                    case 2:
                        CadastrarGaragem(sistema);
                        break;
                    case 3:
                        IniciarJornada(sistema);
                        break;
                    case 4:
                        EncerrarJornada(sistema);
                        break;
                    case 5:
                        LiberarViagem(sistema);
                        break;
                    case 6:
                        ListarGaragem(sistema);
                        break;
                    case 7:
                        InformarQuantidadeViagens(sistema);
                        break;
                    case 8:
                        ListarViagens(sistema);
                        break;
                    case 9:
                        InformarPassageiros(sistema);
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                if (opcao != 0)
                {
                    Console.WriteLine("\nPressione ENTER para continuar...");
                    Console.ReadLine();
                }
            } while (opcao != 0);
        }

        private static void ExibirMenu(SistemaTransporte sistema)
        {
            Console.Clear();
            Console.WriteLine("================ PROJETO TRANSPORTE ================");
            Console.WriteLine("Jornada: " + (sistema.JornadaIniciada ? "INICIADA" : "ENCERRADA"));
            Console.WriteLine("1. Cadastrar veículo");
            Console.WriteLine("2. Cadastrar garagem");
            Console.WriteLine("3. Iniciar jornada");
            Console.WriteLine("4. Encerrar jornada");
            Console.WriteLine("5. Liberar viagem de uma origem para um destino");
            Console.WriteLine("6. Listar veículos em uma garagem");
            Console.WriteLine("7. Informar quantidade de viagens por trecho");
            Console.WriteLine("8. Listar viagens por trecho");
            Console.WriteLine("9. Informar passageiros transportados por trecho");
            Console.WriteLine("0. Finalizar");
            Console.WriteLine("=====================================================");
        }

        private static void CadastrarVeiculo(SistemaTransporte sistema)
        {
            if (sistema.JornadaIniciada)
            {
                Console.WriteLine("Cadastros só podem ser realizados com a jornada encerrada.");
                return;
            }

            int numero = LerInteiro("Número do veículo: ");
            int capacidade = LerInteiroPositivo("Capacidade de passageiros: ");

            try
            {
                if (sistema.AdicionarVeiculo(new Veiculo(numero, capacidade)))
                    Console.WriteLine("Veículo cadastrado com sucesso!");
                else
                    Console.WriteLine("Número de veículo duplicado ou cadastro inválido.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static void CadastrarGaragem(SistemaTransporte sistema)
        {
            if (sistema.JornadaIniciada)
            {
                Console.WriteLine("Cadastros só podem ser realizados com a jornada encerrada.");
                return;
            }

            string nome = LerTexto("Nome da garagem/aeroporto: ");
            try
            {
                if (sistema.AdicionarGaragem(new Garagem(nome)))
                    Console.WriteLine("Garagem cadastrada com sucesso!");
                else
                    Console.WriteLine("Nome de garagem duplicado ou cadastro inválido.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static void IniciarJornada(SistemaTransporte sistema)
        {
            if (sistema.IniciarJornada())
                Console.WriteLine("Jornada iniciada. Veículos distribuídos alternadamente entre as garagens.");
            else
                Console.WriteLine("Não foi possível iniciar. Cadastre pelo menos 2 garagens e 1 veículo, e encerre a jornada atual.");
        }

        private static void EncerrarJornada(SistemaTransporte sistema)
        {
            List<string> relatorio = sistema.EncerrarJornada();
            if (relatorio == null)
            {
                Console.WriteLine("Não há jornada iniciada.");
                return;
            }

            foreach (string linha in relatorio)
                Console.WriteLine(linha);
            Console.WriteLine("Ocorrências de viagens limpas. Cadastros liberados.");
        }

        private static void LiberarViagem(SistemaTransporte sistema)
        {
            if (!sistema.JornadaIniciada)
            {
                Console.WriteLine("A jornada diária precisa ser iniciada antes de liberar viagens.");
                return;
            }

            string origem = LerTexto("Origem: ");
            string destino = LerTexto("Destino: ");
            int passageiros = LerInteiroNaoNegativo("Quantidade de passageiros: ");
            Viagem viagem = sistema.LiberarViagem(origem, destino, passageiros);

            if (viagem == null)
                Console.WriteLine("Não foi possível liberar a viagem. Verifique garagens, lotação e veículos disponíveis.");
            else
                Console.WriteLine("Viagem liberada: " + viagem);
        }

        private static void ListarGaragem(SistemaTransporte sistema)
        {
            string nome = LerTexto("Nome da garagem: ");
            Garagem garagem = sistema.BuscarGaragem(nome);
            if (garagem == null)
            {
                Console.WriteLine("Garagem não encontrada.");
                return;
            }

            Console.WriteLine("Garagem: " + garagem.Nome);
            Console.WriteLine("Quantidade de veículos: " + garagem.QuantidadeVeiculos());
            Console.WriteLine("Potencial de transporte: " + garagem.PotencialTransporte() + " passageiros");
            Console.WriteLine("Veículos (do primeiro a sair para o último):");
            foreach (Veiculo veiculo in garagem.Veiculos)
                Console.WriteLine("  - " + veiculo);
        }

        private static void InformarQuantidadeViagens(SistemaTransporte sistema)
        {
            LerTrecho(out string origem, out string destino);
            Console.WriteLine("Quantidade de viagens: " + sistema.QuantidadeViagens(origem, destino));
        }

        private static void ListarViagens(SistemaTransporte sistema)
        {
            LerTrecho(out string origem, out string destino);
            List<Viagem> viagens = sistema.BuscarViagens(origem, destino);
            if (viagens.Count == 0)
            {
                Console.WriteLine("Nenhuma viagem encontrada para esse trecho.");
                return;
            }

            foreach (Viagem viagem in viagens)
                Console.WriteLine(viagem);
        }

        private static void InformarPassageiros(SistemaTransporte sistema)
        {
            LerTrecho(out string origem, out string destino);
            Console.WriteLine("Passageiros transportados: " + sistema.QuantidadePassageiros(origem, destino));
        }

        private static void LerTrecho(out string origem, out string destino)
        {
            origem = LerTexto("Origem: ");
            destino = LerTexto("Destino: ");
        }

        private static int LerInteiro(string mensagem)
        {
            int valor;
            while (true)
            {
                Console.Write(mensagem);
                if (int.TryParse(Console.ReadLine(), out valor))
                    return valor;
                Console.WriteLine("Digite um número inteiro válido.");
            }
        }

        private static int LerInteiroPositivo(string mensagem)
        {
            int valor;
            do
            {
                valor = LerInteiro(mensagem);
                if (valor <= 0)
                    Console.WriteLine("O valor deve ser maior que zero.");
            } while (valor <= 0);
            return valor;
        }

        private static int LerInteiroNaoNegativo(string mensagem)
        {
            int valor;
            do
            {
                valor = LerInteiro(mensagem);
                if (valor < 0)
                    Console.WriteLine("O valor não pode ser negativo.");
            } while (valor < 0);
            return valor;
        }

        private static string LerTexto(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string texto = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(texto))
                    return texto.Trim();
                Console.WriteLine("Este campo não pode ficar vazio.");
            }
        }
    }
}
