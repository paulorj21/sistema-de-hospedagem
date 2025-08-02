namespace Sistema_de_Hospedagem.Models;

public class Reserva
{
    public List<Pessoa> Hospedes { get; set; }
    public Suite Suite { get; set; }
    public int DiasReservados { get; set; }

    public Reserva()
    {
        Hospedes = [];
        Suite = new Suite();
    }

    public void CadastrarHospedes(List<Pessoa> hospedes)
    { 
        Hospedes = hospedes.Count <= Suite.Capacidade ? hospedes : throw new ArgumentException("A quantidade de hóspedes não pode exceder a capacidade da suíte.");
    }
    public void CadastrarSuite(Suite suite) => Suite = suite;
    public int ObterQuantidadeHospedes() => Hospedes.Count;
    public decimal CalcularValorDiaria() => DiasReservados >= 10 ? Suite.ValorDiaria * DiasReservados * 0.9M : Suite.ValorDiaria * DiasReservados;
}