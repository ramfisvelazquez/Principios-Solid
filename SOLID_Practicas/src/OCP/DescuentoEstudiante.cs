// ✅ Nuevo tipo agregado SIN modificar código existente — OCP en acción
public class DescuentoEstudiante : IDescuento
{
    public double Calcular(double monto)
    {
        Console.WriteLine("[DescuentoEstudiante] Aplicando 15%");
        return monto * 0.15;
    }
}
