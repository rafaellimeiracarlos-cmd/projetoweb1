using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices.Marshalling;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Digests;
using projeto1.Models;

namespace projeto1.repositorio
{
    public class usuariorepositorio(IConfiguration config)
    {

        private readonly String _connectionString = config.GetConnectionString("conexao");
        public LoginViewModel validar(String email, String senha)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            var sql = "select * from Usuarios WHERE Email= @email AND senha = @senha";

            var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("email", email);
            cmd.Parameters.AddWithValue("@senha", senha);

            using var reader =cmd.ExecuteReader();

            if (reader.Read()) {
        
            return new LoginViewModel

            { id = Convert.ToInt32(reader["id"]) };
               Nome = reader["name"].ToString(),
               Email = reader["Email"].ToString(),
               Nivel = reader["Nivel"].ToString(),
               


            }; 

    }   return null;
}


