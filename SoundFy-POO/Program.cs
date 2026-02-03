using SoundFy_POO;

Album album1 = new Album();
Banda banda1 = new Banda();

banda1.Nome = "Projeto sola";

album1.NomeAlbum = "Homem litúrgico";

Musica musica1 = new Musica(banda1);
musica1.Nome = "Até outra vez";
musica1.Duracao = 232;

Musica musica2 = new Musica(banda1);
musica2.Nome = "Confissões";
musica2.Duracao = 192;

album1.AdicionarMusica(musica1);
album1.AdicionarMusica(musica2);

banda1.AdicionarAlbum(album1);
banda1.Discografia();

album1.ListarMusicas();