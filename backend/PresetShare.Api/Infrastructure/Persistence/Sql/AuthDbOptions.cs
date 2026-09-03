using System.ComponentModel.DataAnnotations;
using Npgsql;

namespace PresetShare.Api.Infrastructure.Persistence.Sql
{
    public sealed class AuthDbOptions
    {
        public const string SectionName = "Postgres";

        [Required(ErrorMessage = "Host is required")]
        public string Host { get; set; } = null!;

        [Required(ErrorMessage = "Database name is required")]
        public string Database { get; set; } = null!;

        [Range(1, 65535, ErrorMessage = "Port must be between 1 and 65535")]
        public int Port { get; set; } = 5432;

        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = null!;

        public string BuildConnectionString()
        {
            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = Host,
                Database = Database,
                Port = Port,
                Username = Username,
                Password = Password,
                Pooling = true
            };

            return builder.ConnectionString;
        }
    }
}
