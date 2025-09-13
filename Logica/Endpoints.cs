using Dapper;
using ExamenCandelo.Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Threading;

namespace ExamenCandelo.Logica
{
    public class Endpoints
    {

        private readonly string _cs;

        public Endpoints(string connectionString) => _cs = connectionString;

        private IDbConnection connection() => new SqlConnection(_cs);

        public async Task<bool> EmailExisteAsync(string email, int? excluirId = null)
        {
            const string sql = @" SELECT COUNT(1) FROM dbo.Usuarios WHERE email = @Email AND (@ExcluirId IS NULL OR Id <> @ExcluirId);";

            using var conn = connection();
            var n = await conn.ExecuteScalarAsync<int>(sql, new { Email = email, ExcluirId = excluirId });
            return n > 0;
        }

        public async Task<IEnumerable<Usuarios>> ObtenerUsuariosAsync()
        {
            const string sql = @" SELECT id, nombre, apellido, email FROM dbo.Usuarios ORDER BY id; ";
            using var conn = connection();
            var usuarios = await conn.QueryAsync<Usuarios>(sql);
            return usuarios;
        }

        public async Task<Usuarios> ObtenerUsuarioPorIdAsync(int id)
        {
            const string sql = @" SELECT id, nombre, apellido, email FROM dbo.Usuarios WHERE id = @Id; ";
            using var conn = connection();
            var usuario = await conn.QuerySingleOrDefaultAsync<Usuarios>(sql, new { Id = id });
            if (usuario == null)
                throw new Exception("No se encontró el usuario");
            return usuario;
        }

        public async Task<int> CrearUsuarioAsync(Usuarios usuario)
        {
            if (await EmailExisteAsync(usuario.email))
                throw new Exception("El email ya existe");
            const string sql = @" INSERT INTO dbo.Usuarios (nombre, apellido, email) VALUES (@Nombre, @Apellido, @Email);
                                  SELECT CAST(SCOPE_IDENTITY() as int); ";
            using var conn = connection();
            var id = await conn.ExecuteScalarAsync<int>(sql, new { usuario.nombre, usuario.apellido, usuario.email });
            return id;
        }

        public async Task EliminarUsuarioAsync(int id)
        {
            const string sql = @" DELETE FROM dbo.Usuarios WHERE id = @Id; ";
            using var conn = connection();
            var n = await conn.ExecuteAsync(sql, new { Id = id });
            if (n == 0)
                throw new Exception("No se encontró el usuario");
        }

        




    }
}