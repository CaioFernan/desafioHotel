using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;

List<Reserva> Reservas = new List<Reserva>(); // Lista de reservas

int quantidadePessoa;
int opcao = 0;

while (opcao != 3)
{
    Console.WriteLine("------- Seja bem-vindo ao sistema de reservas The Place Hotel ------");
    Console.WriteLine("1 - Cadastrar");
    Console.WriteLine("2 - Listar");
    Console.WriteLine("3 - Sair");
    Console.WriteLine("4 - Check-out");

    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            // Cria uma nova reserva a cada cadastro
            Reserva r = new Reserva(); 
            List<Pessoa> Hospedes = new List<Pessoa>();
            Pessoa p = new Pessoa();
            Suite s = new Suite();

            Console.WriteLine("Digite o nome do hóspede anfitrião:");
            p.Nome = Console.ReadLine();

            Console.WriteLine("Digite o sobrenome:");
            p.Sobrenome = Console.ReadLine();
            Hospedes.Add(p); // adiciona o hóspede à lista desta reserva

            Console.WriteLine("Digite quantas pessoas irão se hospedar:");
            quantidadePessoa = int.Parse(Console.ReadLine());

            Console.WriteLine("Serão quantos dias de hospedagem?");
            r.DiasReservados = int.Parse(Console.ReadLine());

            string suites = "";
            bool opcaoValida = false;

            do
            {
                Console.WriteLine(@"Digite qual a suíte o hóspede escolheu: 
                1 - Básica 
                    * 1 cama de casal 
                    * Ar-condicionado 
                    * TV aberta 
                2 - Intermediária 
                    * 1 cama de casal 
                    * 2 camas de solteiro 
                    * Ar-condicionado 
                    * TV a cabo e aberta 
                    * Frigobar 
                3 - Premium 
                    * 2 camas de casal 
                    * 2 camas de solteiro 
                    * Ar-condicionado 
                    * TV a cabo e aberta 
                    * Frigobar 
                    * Café da manhã 
                    * Serviço de quarto 
                    * Vista para o mar");

                suites = Console.ReadLine();
                if (suites == "1" || suites == "2" || suites == "3")
                {
                    opcaoValida = true;
                }
                s.TipoSuite = suites;
            } while (opcaoValida == false);

            if (s.TipoSuite == "1")
            {
                s.Capacidade = 1;
                if (quantidadePessoa > s.Capacidade)
                {
                    throw new ArgumentException($"A suíte comporta apenas {s.Capacidade} hóspede(s).");
                }
                else
                {
                    s.TipoSuite = "Básica";
                    Console.WriteLine($"A suíte escolhida é a Básica e comporta {s.Capacidade} pessoa(s).");
                    s.ValorDiaria = 120.00m;
                    r.CadastrarSuite(s);
                    r.CadastrarHospede(Hospedes);
                    r.CalcularValordaDiaria();
                }
            }
            else if (s.TipoSuite == "2")
            {
                s.Capacidade = 3;
                if (quantidadePessoa > s.Capacidade)
                {
                    throw new ArgumentException($"A suíte comporta apenas {s.Capacidade} hóspede(s).");
                }
                else
                {
                    s.TipoSuite = "Intermediária";
                    Console.WriteLine($"A suíte escolhida foi a Intermediária e comporta {s.Capacidade} pessoa(s).");
                    s.ValorDiaria = 250.00m;
                    r.CadastrarSuite(s);
                    r.CadastrarHospede(Hospedes);
                    r.CalcularValordaDiaria();
                }
            }
            else if (s.TipoSuite == "3")
            {
                s.Capacidade = 4;
                if (quantidadePessoa > s.Capacidade)
                {
                    throw new ArgumentException($"A suíte comporta apenas {s.Capacidade} hóspede(s).");
                }
                else
                {
                    s.TipoSuite = "Premium";
                    Console.WriteLine($"A suíte escolhida foi a Premium e comporta {s.Capacidade} pessoa(s).");
                    s.ValorDiaria = 580.00M;
                    r.CadastrarSuite(s);
                    r.CadastrarHospede(Hospedes);
                    r.CalcularValordaDiaria();
                }
            }
            // Salva essa reserva na lista
            Reservas.Add(r);
            using (var db = new AppDbContext())
            {
                db.Reservas.Add(r);
                db.SaveChanges();
            }
            break;

        case 2:
            using (var db = new AppDbContext())
            {
                // Carrega reservas com seus hóspedes e suíte
                var reservas = db.Reservas
                    .Include(r => r.Hospedes)
                    .Include(r => r.Suite)
                    .ToList();

                if (reservas.Count == 0)
                {
                    Console.WriteLine("Nenhuma reserva cadastrada.");
                }
                else
                {
                    foreach (var reserva in reservas)
                    {
                        foreach (var hospede in reserva.Hospedes)
                        {
                            Console.WriteLine($"Hóspede {hospede.NomeCompleto} está na suíte {reserva.Suite.TipoSuite}.");
                        }
                    }
                }
            }
            break;

        case 3:
            Console.WriteLine("Programa encerrado. Obrigado por usar o The Place Hotel!");
            break;

        case 4:
            using (var db = new AppDbContext())
            {
                Console.WriteLine("Digite o ID da reserva para check-out:");
                int reservaId = int.Parse(Console.ReadLine());
                var reserva = db.Reservas
                    .Include(r => r.Hospedes)
                    .Include(r => r.Suite)
                    .FirstOrDefault(r => r.Id == reservaId);
                if (reserva == null)
                {
                    Console.WriteLine("Reserva não encontrada.");
                }
                else
                {
                    db.Reservas.Remove(reserva);
                    db.SaveChanges();
                    Console.WriteLine("Check-out realizado com sucesso.");
                }
            }
            break;

        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;
    }
}
