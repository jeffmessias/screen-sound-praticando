class Musica
{
    public Musica(Banda artista, string nome) 
    {
        Artista = artista;
        Nome = nome;
    }

    public string Nome { get; }
    public Banda Artista { get; }
    public int Duracao { get; set; }
    public bool Disponivel { get; set; }
    public string DescricaoResumida => $"A musica {Nome} - Pertence a banda {Artista}";



    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"Nome da musica: {Nome}");
        Console.WriteLine($"Nome do artista: {Artista.Nome}");
        Console.WriteLine($"Duração da musica: {Duracao} segundos");
        if (Disponivel)
        {
            Console.WriteLine("A música está disponível no seu plano.");
        }
        else
        {
            Console.WriteLine("A música não está disponível no seu plano. Adquira o Plano PLUS!");
        }
    }
}

