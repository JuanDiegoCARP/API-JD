
using Proyecto_Final___Inmobiliaria.ApiInmobiliaria.models;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace Proyecto_Final___Inmobiliaria.ApiInmobiliaria.data;

    public class ConexionBD : DbContext
    {
        public ConexionBD(DbContextOptions<ConexionBD> options) : base(options)
        {

        }
        private static readonly string _connectionString = "Server=localhost;User=root;Password=;Database=inmobiliaria-lucasosella;SslMode=none;";
        public static MySqlConnection GetConexion()
        {
            return new MySqlConnection(_connectionString);
        }
        public DbSet<Inmueble> inmueble { get; set; }
        public DbSet<Inquilinos> inquilinos { get; set; }
        public DbSet<Contratos> contratos { get; set; }
        public DbSet<Propietario> propietarios { get; set; }
        public DbSet<Pago> pagos { get; set; }
    }
    

