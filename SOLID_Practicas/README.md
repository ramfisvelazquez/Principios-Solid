# Práctica SOLID — Principios de Diseño Orientado a Objetos

Proyecto de práctica desarrollado en **C#** con **.NET 8** que ilustra los cinco principios SOLID.
Cada principio incluye el código problemático original, la refactorización correcta y las respuestas a las preguntas de análisis.

---

## Tabla de contenidos

1. [Requisitos previos](#1-requisitos-previos)
2. [Cómo ejecutar el proyecto](#2-cómo-ejecutar-el-proyecto)
3. [Estructura del proyecto](#3-estructura-del-proyecto)
4. [Principio S — Single Responsibility (SRP)](#4-principio-s--single-responsibility-srp)
5. [Principio O — Open/Closed (OCP)](#5-principio-o--openclosed-ocp)
6. [Principio L — Liskov Substitution (LSP)](#6-principio-l--liskov-substitution-lsp)
7. [Principio I — Interface Segregation (ISP)](#7-principio-i--interface-segregation-isp)
8. [Principio D — Dependency Inversion (DIP)](#8-principio-d--dependency-inversion-dip)
9. [Tabla resumen](#9-tabla-resumen)

---

## 1. Requisitos previos

Para compilar y ejecutar este proyecto necesitas tener instalado:

- [.NET 8 SDK](https://dotnet.microsoft.com/download) — versión 8.0 o superior
- [Visual Studio Code](https://code.visualstudio.com/)
- Extensión [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) para VS Code

---

## 2. Cómo ejecutar el proyecto

**Opción A — Terminal:**

```bash
dotnet run
```

**Opción B — VS Code:**

Abre la carpeta del proyecto en VS Code y presiona `F5`.

Al ejecutarse, la consola mostrará la demostración de los cinco principios en orden.

---

## 3. Estructura del proyecto

```
SOLID_Practicas/
├── SOLID_Practicas.csproj
├── Program.cs
├── README.md
├── .vscode/
│   ├── launch.json
│   ├── tasks.json
│   └── settings.json
└── src/
    ├── SRP/
    │   ├── ReporteMalo.cs
    │   ├── GeneradorReporte.cs
    │   ├── GuardadorArchivo.cs
    │   └── EnviadorCorreo.cs
    ├── OCP/
    │   ├── DescuentoMalo.cs
    │   ├── IDescuento.cs
    │   ├── DescuentoRegular.cs
    │   ├── DescuentoVIP.cs
    │   └── DescuentoEstudiante.cs
    ├── LSP/
    │   ├── AveMala.cs
    │   ├── IAve.cs
    │   ├── IAveVoladora.cs
    │   ├── Aguila.cs
    │   └── Pinguino.cs
    ├── ISP/
    │   ├── TrabajadorMalo.cs
    │   ├── ILaboral.cs
    │   ├── IBiologico.cs
    │   ├── Humano.cs
    │   └── Robot.cs
    └── DIP/
        ├── UsuarioServiceMalo.cs
        ├── IBaseDatos.cs
        ├── MySQLDatabase.cs
        ├── PostgreSQLDatabase.cs
        └── UsuarioService.cs
```

Cada carpeta dentro de `src/` corresponde a un principio SOLID e incluye el archivo con el código problemático original y los archivos con la solución refactorizada.

---

## 4. Principio S — Single Responsibility (SRP)

> *"Una clase debe tener una sola razón para cambiar."*

### Código problemático

```csharp
public class Reporte
{
    public void GenerarReporte()
    {
        Console.WriteLine("Generando reporte...");
    }

    public void GuardarEnArchivo()
    {
        Console.WriteLine("Guardando archivo...");
    }

    public void EnviarPorCorreo()
    {
        Console.WriteLine("Enviando correo...");
    }
}
```

La clase `Reporte` mezcla tres responsabilidades distintas: generación, almacenamiento y envío. Cualquier cambio en una de ellas obliga a abrir la misma clase y arriesga romper las demás.

### Solución refactorizada

```csharp
// GeneradorReporte.cs — única responsabilidad: generar
public class GeneradorReporte
{
    public void GenerarReporte()
    {
        Console.WriteLine("[GeneradorReporte] Generando reporte...");
    }
}

// GuardadorArchivo.cs — única responsabilidad: guardar
public class GuardadorArchivo
{
    public void GuardarEnArchivo()
    {
        Console.WriteLine("[GuardadorArchivo] Guardando archivo...");
    }
}

// EnviadorCorreo.cs — única responsabilidad: enviar
public class EnviadorCorreo
{
    public void EnviarPorCorreo()
    {
        Console.WriteLine("[EnviadorCorreo] Enviando correo...");
    }
}
```

### Preguntas de análisis

**1. ¿Qué problema tenía el diseño original?**

La clase `Reporte` tenía tres responsabilidades mezcladas. Si el servicio de correo cambiaba, había que abrir la misma clase que genera reportes, aumentando el riesgo de introducir errores en funcionalidades no relacionadas.

**2. ¿Qué ventajas aporta la refactorización?**

Cada clase tiene una única razón para cambiar. Resultan más pequeñas, fáciles de leer, probables de forma aislada y reutilizables en otros contextos del sistema.

**3. ¿Qué ocurriría si el sistema crece?**

Sin SRP, la clase original se convertiría en una *God Class* con docenas de métodos sin relación entre sí. Con SRP aplicado, cada módulo crece de forma independiente sin afectar a los demás.

---

## 5. Principio O — Open/Closed (OCP)

> *"El software debe estar abierto para extensión, pero cerrado para modificación."*

### Código problemático

```csharp
public class Descuento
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
```

Cada vez que aparece un nuevo tipo de cliente hay que modificar `Calcular()`, lo que aumenta la complejidad y el riesgo de romper los casos existentes.

### Solución refactorizada

```csharp
// IDescuento.cs — contrato que todos los descuentos deben cumplir
public interface IDescuento
{
    double Calcular(double monto);
}

// DescuentoRegular.cs
public class DescuentoRegular : IDescuento
{
    public double Calcular(double monto) => monto * 0.05;
}

// DescuentoVIP.cs
public class DescuentoVIP : IDescuento
{
    public double Calcular(double monto) => monto * 0.10;
}

// DescuentoEstudiante.cs — nuevo tipo agregado sin modificar nada existente
public class DescuentoEstudiante : IDescuento
{
    public double Calcular(double monto) => monto * 0.15;
}
```

### Preguntas de análisis

**1. ¿Por qué este código no es escalable?**

Cada nuevo tipo de cliente requiere agregar un bloque `if` a la clase existente. Con el tiempo, la función `Calcular` se vuelve imposible de mantener y cada cambio pone en riesgo los casos anteriores.

**2. ¿Cómo ayuda el polimorfismo?**

Permite tratar todos los descuentos de forma uniforme a través de `IDescuento`. El código que los consume no necesita conocer el tipo concreto; simplemente llama a `Calcular()` y el objeto sabe qué hacer.

**3. ¿Qué ventaja ofrece OCP en proyectos grandes?**

Los módulos estables no se modifican, eliminando el riesgo de regresiones. Añadir soporte para un nuevo tipo de descuento equivale únicamente a crear una clase nueva que implementa `IDescuento`.

---

## 6. Principio L — Liskov Substitution (LSP)

> *"Los objetos de una subclase deben poder sustituir a los de la clase base sin alterar el comportamiento del programa."*

### Código problemático

```csharp
public class Ave
{
    public virtual void Volar()
    {
        Console.WriteLine("Volando...");
    }
}

public class Pinguino : Ave
{
    public override void Volar()
    {
        throw new Exception("Los pingüinos no vuelan");
    }
}
```

`Pinguino` hereda un método que no puede cumplir. Cualquier código que trabaje con un `Ave` y llame a `Volar()` fallará en tiempo de ejecución si recibe un `Pinguino`.

### Solución refactorizada

```csharp
// IAve.cs — comportamiento común a todas las aves
public interface IAve
{
    void Moverse();
    void Comer();
}

// IAveVoladora.cs — extensión solo para aves que sí vuelan
public interface IAveVoladora : IAve
{
    void Volar();
}

// Aguila.cs — implementa IAveVoladora porque sí vuela
public class Aguila : IAveVoladora
{
    public void Volar()   => Console.WriteLine("[Aguila] Volando...");
    public void Moverse() => Console.WriteLine("[Aguila] Moviéndose...");
    public void Comer()   => Console.WriteLine("[Aguila] Comiendo...");
}

// Pinguino.cs — implementa solo IAve, nunca promete volar
public class Pinguino : IAve
{
    public void Moverse() => Console.WriteLine("[Pingüino] Nadando...");
    public void Comer()   => Console.WriteLine("[Pingüino] Comiendo peces...");
}
```

### Preguntas de análisis

**1. ¿Por qué el pingüino viola LSP?**

Porque hereda el método `Volar()` sin poder cumplirlo. Al sustituir un `Ave` por un `Pinguino`, el comportamiento esperado se rompe con una excepción en tiempo de ejecución.

**2. ¿Qué riesgos genera esto?**

Errores difíciles de detectar: el compilador no avisa porque el tipo estático es correcto, pero en ejecución el programa falla. También viola el principio de mínima sorpresa para quien usa la clase.

**3. ¿Cómo mejorarías la jerarquía?**

Separando la capacidad de volar en una interfaz específica `IAveVoladora`, implementada únicamente por las aves que realmente vuelan. Así, el pingüino nunca hace una promesa que no puede cumplir.

---

## 7. Principio I — Interface Segregation (ISP)

> *"Ningún cliente debe ser forzado a depender de métodos que no utiliza."*

### Código problemático

```csharp
public interface ITrabajador
{
    void Trabajar();
    void Comer();
}

public class Robot : ITrabajador
{
    public void Trabajar()
    {
        Console.WriteLine("Trabajando...");
    }

    public void Comer()
    {
        throw new Exception("Los robots no comen");
    }
}
```

`Robot` está obligado a implementar `Comer()` aunque no tenga ningún sentido para él, lo que genera código muerto o excepciones inesperadas.

### Solución refactorizada

```csharp
// ILaboral.cs — comportamiento laboral
public interface ILaboral
{
    void Trabajar();
}

// IBiologico.cs — comportamiento biológico
public interface IBiologico
{
    void Comer();
}

// Humano.cs — implementa ambas porque trabaja y come
public class Humano : ILaboral, IBiologico
{
    public void Trabajar() => Console.WriteLine("[Humano] Trabajando...");
    public void Comer()    => Console.WriteLine("[Humano] Comiendo...");
}

// Robot.cs — implementa solo ILaboral, no necesita Comer()
public class Robot : ILaboral
{
    public void Trabajar() => Console.WriteLine("[Robot] Trabajando sin parar...");
}
```

### Preguntas de análisis

**1. ¿Qué problema presenta esta interfaz?**

Fuerza a `Robot` a implementar `Comer()`, que no le corresponde. Esto genera código muerto en el mejor caso y excepciones en tiempo de ejecución en el peor.

**2. ¿Cómo mejora ISP el diseño?**

Las clases solo implementan los métodos que realmente necesitan. Las interfaces son más pequeñas, cohesivas y fáciles de combinar según el comportamiento que se requiera.

**3. ¿Qué ventajas ofrece dividir interfaces?**

Mayor flexibilidad y menor acoplamiento. Un cambio en `IBiologico` solo afecta a las clases que lo implementan; `Robot` queda completamente aislado de esa modificación.

---

## 8. Principio D — Dependency Inversion (DIP)

> *"Los módulos de alto nivel no deben depender de módulos de bajo nivel. Ambos deben depender de abstracciones."*

### Código problemático

```csharp
public class MySQLDatabase
{
    public void Guardar()
    {
        Console.WriteLine("Guardando en MySQL");
    }
}

public class UsuarioService
{
    private MySQLDatabase db = new MySQLDatabase();

    public void CrearUsuario()
    {
        db.Guardar();
    }
}
```

`UsuarioService` está soldado a `MySQLDatabase`. Cambiar el motor de base de datos implica modificar el servicio directamente.

### Solución refactorizada

```csharp
// IBaseDatos.cs — abstracción de la que dependen ambos módulos
public interface IBaseDatos
{
    void Guardar();
}

// MySQLDatabase.cs
public class MySQLDatabase : IBaseDatos
{
    public void Guardar() => Console.WriteLine("[MySQL] Guardando...");
}

// PostgreSQLDatabase.cs — alternativa intercambiable sin tocar el servicio
public class PostgreSQLDatabase : IBaseDatos
{
    public void Guardar() => Console.WriteLine("[PostgreSQL] Guardando...");
}

// UsuarioService.cs — depende de la abstracción, no de la implementación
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
```

**Uso con inyección de dependencias:**

```csharp
// Usando MySQL
var servicio = new UsuarioService(new MySQLDatabase());
servicio.CrearUsuario();

// Cambiando a PostgreSQL sin tocar UsuarioService
var servicio2 = new UsuarioService(new PostgreSQLDatabase());
servicio2.CrearUsuario();
```

### Preguntas de análisis

**1. ¿Por qué el acoplamiento es un problema?**

Si `MySQLDatabase` cambia su API, `UsuarioService` también debe cambiar. Ambas clases evolucionan juntas aunque su lógica sea completamente distinta.

**2. ¿Qué ventajas ofrece depender de abstracciones?**

`UsuarioService` no sabe ni le importa qué motor de base de datos se usa. El motor puede cambiarse, actualizarse o reemplazarse sin tocar una sola línea del servicio.

**3. ¿Cómo ayuda DIP en pruebas unitarias?**

En los tests se puede inyectar una implementación falsa de `IBaseDatos` (un *mock* o *stub*) que no toca ningún servidor real, haciendo las pruebas rápidas, aisladas y repetibles.

---

## 9. Tabla resumen

| # | Principio | Problema que resuelve | Técnicas aplicadas |
|---|---|---|---|
| S | Single Responsibility (SRP) | Clases con múltiples responsabilidades | Separación en clases independientes |
| O | Open/Closed (OCP) | Código que se modifica en cada extensión | Interfaces + polimorfismo |
| L | Liskov Substitution (LSP) | Subclases que rompen el contrato de la base | Interfaces específicas por comportamiento |
| I | Interface Segregation (ISP) | Interfaces que obligan a métodos innecesarios | Interfaces pequeñas y cohesivas |
| D | Dependency Inversion (DIP) | Acoplamiento a implementaciones concretas | Interfaces + inyección de dependencias |

---

*Proyecto desarrollado como práctica académica de diseño orientado a objetos con los principios SOLID en C# / .NET 8.*