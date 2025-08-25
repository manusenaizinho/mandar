using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace biblio
{
    public class SessaoRepositorio
    {
        private readonly string connectionString;

        public SessaoRepositorio(string connStr)
        {
            connectionString = connStr;
        }

        public void Cadastrar(Filme filme)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("INSERT INTO Filmes (Titulo, Genero, Ano) VALUES (@Titulo, @Genero, @Ano)", con);
            cmd.Parameters.AddWithValue("@Titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@Genero", filme.Genero);
            cmd.Parameters.AddWithValue("@Ano", filme.Ano);
            cmd.ExecuteNonQuery();
        }

        public List<Filme> Listar()
        {
            var lista = new List<Filme>();
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("SELECT IdFilme, Titulo, Genero, Ano FROM Filmes", con);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Filme
                {
                    IdFilme = (int)reader["IdFilme"],
                    Titulo = reader["Titulo"].ToString(),
                    Genero = reader["Genero"].ToString(),
                    Ano = (int)reader["Ano"]
                });
            }
            return lista;
        }

        public void Atualizar(Filme filme)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("UPDATE Filmes SET Titulo=@Titulo, Genero=@Genero, Ano=@Ano WHERE IdFilme=@IdFilme", con);
            cmd.Parameters.AddWithValue("@Titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@Genero", filme.Genero);
            cmd.Parameters.AddWithValue("@Ano", filme.Ano);
            cmd.Parameters.AddWithValue("@IdFilme", filme.IdFilme);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int id)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("DELETE FROM Filmes WHERE IdFilme=@IdFilme", con);
            cmd.Parameters.AddWithValue("@IdFilme", id);
            cmd.ExecuteNonQuery();
        }
    }
}
