public class Caminhao : Veiculo, Imanuntencao
{
    public Caminhao(string identificacao, double capacidadeCarga, string tipoCombustivel)
    : base(identificacao, capacidadeCarga, tipoCombustivel){}

    public override string RegistrarEntrega()
    {
        return $"Caminhão {identificacao} registrou uma entrega de carga pesada.";
    }

    public string RealizarManuntencao()
    {
        return $"Caminhão {identificacao} passou por manutenção.";
    }
}