// ❌ CÓDIGO MALO — Viola OCP: modificar la clase para cada nuevo tipo de cliente
public class DescuentoMalo
{
    public double Calcular(string tipoCliente, double monto)
    {
        if (tipoCliente == "Regular")
            return monto * 0.05;

        if (tipoCliente == "VIP")
            return monto * 0.10;

        return 0;
    }
}
