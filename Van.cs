public class Van : Veiculo, Imanuntencao
{
    public Van(string identificacao, double capacidadeCarga, string tipoCombustivel)
    : base(identificacao, capacidadeCarga, tipoCombustivel){}

    public override string RegistrarEntrga()
    {
        return $"Van {identificacao} registrou uma entrega.";
    }

    public string RealizarManuntencao()
    {
        return $"Van {identificacao} passou por manutenção.";
    }
}