using system;
using system.collections.generic;

class program
{
    static void main(string[] args)
    {
        Veiculo caminhao = new Caminhao("CAM-001", 15000, "Diesel");
        Veiculo Van = new Van("VAN-001", 3500, "Gasolina");

        List<Veiculo> frota = new List<Veiculo> { caminhao, van };
        foreach (Veiculo v in frota)
        {
            Console.Writeline($"Identificação: {v.Identificação}");
            Console.Writeline($"Capacidade de Carga: {v.CapacidadeCarga} kg");
            Console.Writeline($"Tipo de combustível: {v.TipoCombustível}");
            Console.Writeline(v.RegistrarEntrega());

            Imanuntencao manutencao = (Imanuntencao)v;
            Console.Writeline(manuntencao.RealizarManuntencao());
            Console.Writeline("-----------------------------");
        }
    }
}