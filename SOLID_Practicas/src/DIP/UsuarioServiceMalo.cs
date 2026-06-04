// ❌ CÓDIGO MALO — Viola DIP: acoplamiento directo a una implementación concreta
public class MySQLDatabaseMala
{
    public void Guardar() => Console.WriteLine("Guardando en MySQL");
}

public class UsuarioServiceMalo
{
    private MySQLDatabaseMala db = new MySQLDatabaseMala(); // ← dependencia concreta

    public void CrearUsuario()
    {
        db.Guardar();
    }
}
