// ✅ Implementación alternativa — se intercambia SIN tocar UsuarioService
public class PostgreSQLDatabase : IBaseDatos
{
    public void Guardar() => Console.WriteLine("[PostgreSQLDatabase] Guardando en PostgreSQL...");
}
