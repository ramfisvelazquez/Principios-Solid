// ✅ El servicio depende de la ABSTRACCIÓN — inyección de dependencias por constructor
public class UsuarioService
{
    private readonly IBaseDatos _db;

    public UsuarioService(IBaseDatos db)
    {
        _db = db;
    }

    public void CrearUsuario()
    {
        Console.WriteLine("[UsuarioService] Creando usuario...");
        _db.Guardar();
    }
}
