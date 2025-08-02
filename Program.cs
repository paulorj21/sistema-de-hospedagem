using Sistema_de_Hospedagem.Models;

List<Pessoa> hospedes = [];

Pessoa p1 = new() { Nome = "Hóspede 1" };
Pessoa p2 = new() { Nome = "Hóspede 2" };

hospedes.Add(p1);
hospedes.Add(p2);

Suite suite = new() { TipoSuite = "Premium", Capacidade = 2, ValorDiaria = 30 };

Reserva reserva = new() { DiasReservados = 10 };
reserva.CadastrarSuite(suite);
reserva.CadastrarHospedes(hospedes);

Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor diária: {reserva.CalcularValorDiaria()}");