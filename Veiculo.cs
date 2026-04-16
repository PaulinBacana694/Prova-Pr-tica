public abstract class Veiculo
{
    protected string identificacao;
    protected double capacidadeCarga;
    protected string tipoCombustivel;

    public Veiculo(string identificacao, double capacidadeCarga, string tipoCombustivel)
    {
        this.identificacao = identificacao;
        this.capacidadeCarga = capacidadeCarga;
        this.tipoCombustivel = tipoCombustivel;
    }

    public string Identificacao { get => identificacao; set => identificacao = value;}
    public double CapacidadeCarga { get => capacidadeCarga; set => capacidadeCarga = value;}
    public string TipoCombustivel { get => tipoCombustivel; set => tipoCombustivel = value;}

    public abstract string RegistrarEntrega();
}