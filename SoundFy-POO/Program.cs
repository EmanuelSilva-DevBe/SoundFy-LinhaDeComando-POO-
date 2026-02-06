using SoundFy_POO;

Album album1 = new Album("Homem litúrgico");
Banda banda1 = new Banda("Projeto Sola");



Musica musica1 = new Musica(banda1, "Até outra vez", 232)
{
    Disponivel = true
};

Musica musica2 = new Musica(banda1, "Confissões", 192)
{
    Disponivel = true
};

album1.AdicionarMusica(musica1);
album1.AdicionarMusica(musica2);

banda1.AdicionarAlbum(album1);
banda1.Discografia();

album1.ListarMusicas();