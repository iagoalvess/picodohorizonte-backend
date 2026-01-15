namespace PicoDoHorizonte.Business.Produto.Models.Dashboard;

public class MetricaModel
{
    public string Label { get; set; }
    public int Valor { get; set; }
}

public class MetricaTemporalModel
{
    public DateTime Data { get; set; }
    public int Valor { get; set; }
}