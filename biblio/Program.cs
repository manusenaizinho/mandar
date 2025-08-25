using biblio;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        // Ajuste a string de conexão para seu banco
        string connStr = @"Server=SEU_SERVIDOR_SQL;Database=CinemaDB;Trusted_Connection=True;";

        var repo = new FilmeRepositorio(connStr);

        while (true)
        {
            Console.WriteLine("\n--- MENU CINEMA ---");
            Console.WriteLine("1. Cadastrar Filme");
            Console.WriteLine("2. Listar Filmes");
            Console.WriteLine("3. Atualizar Filme");
            Console.WriteLine("4. Excluir Filme");
            Console.WriteLine("5. Sair");
            Console.Write("Escolha uma opção: ");

            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    CadastrarFilme(repo);
                    break;
                case "2":
                    ListarFilmes(repo);
                    break;
                case "3":
                    AtualizarFilme(repo);
                    break;
                case "4":
                    ExcluirFilme(repo);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    static void CadastrarFilme(FilmeRepositorio repo)
    {
        Console.Write("Título: ");
        var titulo = Console.ReadLine();
        Console.Write("Gênero: ");
        var genero = Console.ReadLine();
        Console.Write("Ano: ");
        if (!int.TryParse(Console.ReadLine(), out int ano))
        {
            Console.WriteLine("Ano inválido!");
            return;
        }

        var filme = new Filme { Titulo = titulo, Genero = genero, Ano = ano };
        repo.Cadastrar(filme);
        Console.WriteLine("Filme cadastrado!");
    }

    static void ListarFilmes(FilmeRepositorio repo)
    {
        var filmes = repo.Listar();
        if (!filmes.Any())
        {
            Console.WriteLine("Nenhum filme cadastrado.");
            return;
        }

        foreach (var f in filmes)
        {
            Console.WriteLine($"{f.IdFilme}: {f.Titulo} - {f.Genero} ({f.Ano})");
        }
    }

    static void AtualizarFilme(FilmeRepositorio repo)
    {
        ListarFilmes(repo);
        Console.Write("Informe o ID do filme para atualizar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido!");
            return;
        }

        Console.Write("Novo título: ");
        var titulo = Console.ReadLine();
        Console.Write("Novo gênero: ");
        var genero = Console.ReadLine();
        Console.Write("Novo ano: ");
        if (!int.TryParse(Console.ReadLine(), out int ano))
        {
            Console.WriteLine("Ano inválido!");
            return;
        }

        var filme = new Filme { IdFilme = id, Titulo = titulo, Genero = genero, Ano = ano };
        repo.Atualizar(filme);
        Console.WriteLine("Filme atualizado!");
    }

    static void ExcluirFilme(FilmeRepositorio repo)
    {
        ListarFilmes(repo);
        Console.Write("Informe o ID do filme para excluir: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido!");
            return;
        }

        repo.Excluir(id);
        Console.WriteLine("Filme excluído!");
    }
}


public class FilmeRepositorio
{
    private readonly string connectionString;

    public FilmeRepositorio(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void AtualizarFilme(Filme filme)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string sql = "UPDATE Filmes SET Titulo=@Titulo, Genero=@Genero, Ano=@Ano WHERE IdFilme=@IdFilme";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@Genero", filme.Genero);
            cmd.Parameters.AddWithValue("@Ano", filme.Ano);
            cmd.Parameters.AddWithValue("@IdFilme", filme.IdFilme);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void ExcluirFilme(int idFilme)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string sql = "DELETE FROM Filmes WHERE IdFilme=@IdFilme";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdFilme", idFilme);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public Filme ObterFilmePorId(int idFilme)
    {
        Filme filme = null;

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string sql = "SELECT IdFilme, Titulo, Genero, Ano FROM Filmes WHERE IdFilme=@IdFilme";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@IdFilme", idFilme);

            con.Open();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    filme = new Filme
                    {
                        IdFilme = (int)reader["IdFilme"],
                        Titulo = reader["Titulo"].ToString(),
                        Genero = reader["Genero"].ToString(),
                        Ano = (int)reader["Ano"]
                    };
                }
            }
        }

        return filme;
    }

    internal void Atualizar(Filme filme)
    {
        throw new NotImplementedException();
    }

    internal void Cadastrar(Filme filme)
    {
        throw new NotImplementedException();
    }

    internal void Excluir(int id)
    {
        throw new NotImplementedException();
    }

    internal IEnumerable<Filme> Listar()
    {
        var filmes = new List<Filme>();
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string sql = "SELECT IdFilme, Titulo, Genero, Ano FROM Filmes";
            SqlCommand cmd = new SqlCommand(sql, con);
            con.Open();
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    filmes.Add(new Filme
                    {
                        IdFilme = (int)reader["IdFilme"],
                        Titulo = reader["Titulo"].ToString(),
                        Genero = reader["Genero"].ToString(),
                        Ano = (int)reader["Ano"]
                    });
                }
            }
        }
        return filmes;
    }
}