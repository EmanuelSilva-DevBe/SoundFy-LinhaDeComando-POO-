namespace SoundFy_POO;

public class Banda
{
    private List<Album> albums = new List<Album>();

    public Banda(string nome)
    {
        Nome = nome;
    }
    
    public string Nome { get; }


    public void AdicionarAlbum(Album album)
    {
        albums.Add(album);
    }

    public void Discografia()
    {
        Console.WriteLine($"\nAlbums da banda {Nome}\n");

        foreach (var album in albums)
        {
            Console.WriteLine($"Album: {album.NomeAlbum} | Duração Total: {album.DuracaoTotal} segundos");
        }
    }
    
    
}