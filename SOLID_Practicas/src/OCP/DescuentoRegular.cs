// ✅ Implementación para cliente Regular
public class DescuentoRegular : IDescuento
{
    public double Calcular(double monto)
    {
        Console.WriteLine("[DescuentoRegular] Aplicando 5%");
        return monto * 0.05;
    }
}
