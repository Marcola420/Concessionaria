using System.Globalization;
using static Program;

internal class Program
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Nome} - CPF: {CPF}";
        }

    }

    public class Vendedor
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Usuario { get; set; }
        public string Senha { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Nome} (Usuário: {Usuario})";
        }
    }


    public class Veiculos
    {
        public int Id { get; set; }
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public double Preco { get; set; }
        public override string ToString()
        {
            return $"[{Id}] {Marca} {Modelo} - R$ {Preco}";
        }
    }

    public class Atividade
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public Cliente Cliente { get; set; }
        public Vendedor Vendedor { get; set; }
        public Veiculos Veiculos { get; set; }
        public DateTime Data { get; set; }

        public override string ToString()
        {
            return $"{Tipo} | Cliente: {Cliente.Nome} | Veículo: {Veiculos.Modelo} | Vendedor: {Vendedor.Nome} | Data: {Data:d}";
        }

    }
}

namespace ConcessionariaApp
{
    class Program
    {
        static List<Cliente> clientes = new();
        static List<Vendedor> vendedores = new();
        static List<Veiculos> veiculos = new();
        static List<Atividade> atividades = new();

        static void Main()
        {
            
            if (vendedores.Count == 0)
                CriarVendedorPadrao();

            Console.WriteLine("=== CONCESSIONÁRIA ===");
            var vendedor = Login();

            int opcao;
            do
            {
                Console.WriteLine("\nSelecione uma ação:");
                Console.WriteLine("1 - Registrar Venda");
                Console.WriteLine("2 - Registrar Reserva");
                Console.WriteLine("3 - Registrar Aquisição");
                Console.WriteLine("4 - Listar Clientes");
                Console.WriteLine("5 - Listar Veículos");
                Console.WriteLine("6 - Listar Atividades");
                Console.WriteLine("7 - Sair");
                Console.Write("Opção: ");
                opcao = int.Parse(Console.ReadLine() ?? "0");

                switch (opcao)
                {
                    case 1:
                        RegistrarAtividade("Venda", vendedor);
                        break;
                    case 2:
                        RegistrarAtividade("Reserva", vendedor);
                        break;
                    case 3:
                        RegistrarAtividade("Aquisição", vendedor);
                        break;
                    case 4:
                        Listar(clientes);
                        break;
                    case 5:
                        Listar(veiculos);
                        break;
                    case 6:
                        Listar(atividades);
                        break;
                }

            } while (opcao != 7);

    
        }

        static void CriarVendedorPadrao()
        {
            vendedores.Add(new Vendedor { Id = 1, Nome = "Admin", Usuario = "admin", Senha = "123" });
            
        }

        static Vendedor Login()
        {
            while (true)
            {
                Console.Write("\nUsuário: ");
                string usuario = Console.ReadLine();
                Console.Write("Senha: ");
                string senha = Console.ReadLine();

                var vendedor = vendedores.FirstOrDefault(v => v.Usuario == usuario && v.Senha == senha);
                if (vendedor != null)
                {
                    Console.WriteLine($"Bem-vindo, {vendedor.Nome}!");
                    return vendedor;
                }
                Console.WriteLine("Usuário ou senha inválidos. Tente novamente.");
            }
        }

        static void RegistrarAtividade(string tipo, Vendedor vendedor)
        {
            Console.WriteLine($"\n--- Registrar {tipo} ---");

            var cliente = SelecionarOuCriarCliente();
            var veiculo = SelecionarOuCriarVeiculo();

            var atividade = new Atividade
            {
                Id = atividades.Count + 1,
                Tipo = tipo,
                Cliente = cliente,
                Vendedor = vendedor,
                Veiculos = veiculo,
                Data = DateTime.Now
            };

            atividades.Add(atividade);
            Console.WriteLine("Atividade registrada com sucesso!");
        }

        static Cliente SelecionarOuCriarCliente()
        {
            Console.WriteLine("\nClientes cadastrados:");
            Listar(clientes);
            Console.Write("Digite o ID do cliente (ou 0 para novo): ");
            int id = int.Parse(Console.ReadLine());

            if (id == 0)
            {
                var c = new Cliente
                {
                    Id = clientes.Count + 1,
                    Nome = Ler("Nome do cliente: "),
                    CPF = Ler("CPF: ")
                };
                clientes.Add(c);
                return c;
            }
            return clientes.First(c => c.Id == id);
        }

        static Veiculos SelecionarOuCriarVeiculo()
        {
            Console.WriteLine("\nVeículos cadastrados:");
            Listar(veiculos);
            Console.Write("Digite o ID do veículo (ou 0 para novo): ");
            int id = int.Parse(Console.ReadLine());

            if (id == 0)
            {
                var v = new Veiculos
                {
                    Id = veiculos.Count + 1,
                    Marca = Ler("Marca: "),
                    Modelo = Ler("Modelo: "),
                    Preco = double.Parse(Ler("Preço: "))
                };
                veiculos.Add(v);
                return v;
            }
            return veiculos.First(v => v.Id == id);
        }

        static void Listar<T>(List<T> lista)
        {
            if (lista.Count == 0)
                Console.WriteLine("(nenhum item cadastrado)");
            else
                lista.ForEach(i => Console.WriteLine(i));
        }

        static string Ler(string msg)
        {
            Console.Write(msg);
            return Console.ReadLine();
        }
    }
}

