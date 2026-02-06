namespace SoundFy_POO;

public class Episodio
{

    public Episodio(string titulo, int ordem)
    {
        Titulo = titulo;
        Ordem = ordem;
    }
    
    private List<string> convidados = new List<string>();
    
    public int DuracaoEmSeg { get; set; }

    public int Ordem { get; }

    public string Resumo { get; set; }

    public string Titulo { get; }

    public void AdicionarConvidado(string nomeConvidado)
    {
        convidados.Add(nomeConvidado);
        Console.WriteLine($"O convidado {nomeConvidado} foi adicionado ao episódio {Titulo} com sucesso");
    }
}