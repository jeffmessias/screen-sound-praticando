Banda cpm22 = new Banda("cpm22");
    
Album albumDoCpm22 = new Album("Desordem");

Musica musica1 = new Musica(cpm22, "O mundo da voltas")
{
    Duracao = 231,
    Disponivel = true,
};

Musica musica2 = new Musica(cpm22, "1 minuto para o fim do mundo");
musica2.Duracao = 354;

albumDoCpm22.AdicionaMusica(musica1);
albumDoCpm22.AdicionaMusica(musica2);
cpm22.AdicionarAlbum(albumDoCpm22);

musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();
albumDoCpm22.ExibirMusicasDoAlbum();
cpm22.ExibirDiscografia();