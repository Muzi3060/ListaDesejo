namespace ListaDesejo.Models;

public class JogoDesejado
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public DateTime AdicionadoEm { get; set; }
    
}