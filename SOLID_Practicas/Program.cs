// ╔══════════════════════════════════════════════════════════════╗
// ║        PRÁCTICA SOLID — Principios de Diseño en C#          ║
// ║   S = SRP  O = OCP  L = LSP  I = ISP  D = DIP              ║
// ╚══════════════════════════════════════════════════════════════╝

Console.WriteLine("===========================================");
Console.WriteLine("  PRINCIPIOS SOLID — Demostración");
Console.WriteLine("===========================================\n");

// ── Parte 1: SRP — Single Responsibility Principle ──────────
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("  PARTE 1 — SRP: Single Responsibility");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

var generador = new GeneradorReporte();
var guardador = new GuardadorArchivo();
var enviador  = new EnviadorCorreo();

generador.GenerarReporte();
guardador.GuardarEnArchivo();
enviador.EnviarPorCorreo();

/*
  Preguntas de análisis:
  1. ¿Qué problema tenía el diseño original?
     La clase Reporte tenía 3 responsabilidades mezcladas. Si cambiaba
     el servicio de correo, había que abrir la misma clase que genera reportes.

  2. ¿Qué ventajas aporta la refactorización?
     Cada clase cambia por una única razón. Son más pequeñas, fáciles
     de entender, probar y mantener.

  3. ¿Qué ocurriría si el sistema crece?
     Sin SRP, la clase original se convertiría en una "God Class" con
     docenas de métodos sin relación. Con SRP, cada módulo crece
     de forma independiente.
*/

// ── Parte 2: OCP — Open/Closed Principle ────────────────────
Console.WriteLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("  PARTE 2 — OCP: Open/Closed Principle");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

double monto = 1000;
List<IDescuento> descuentos = new()
{
    new DescuentoRegular(),
    new DescuentoVIP(),
    new DescuentoEstudiante()   // ← nuevo tipo sin tocar código existente
};

foreach (var d in descuentos)
{
    double ahorro = d.Calcular(monto);
    Console.WriteLine($"   Ahorro: {ahorro:C}");
}

/*
  Preguntas de análisis:
  1. ¿Por qué este código no es escalable?
     Cada nuevo tipo de cliente requería un nuevo if, lo que aumenta
     la complejidad ciclomática y el riesgo de romper casos existentes.

  2. ¿Cómo ayuda el polimorfismo?
     Permite tratar todos los descuentos de forma uniforme a través
     de la interfaz IDescuento. El código llamador no necesita saber
     qué tipo concreto tiene.

  3. ¿Qué ventaja ofrece OCP en proyectos grandes?
     Los módulos estables no se modifican (menos riesgo de regresiones).
     Las extensiones se añaden como nuevas clases, no como nuevos ifs.
*/

// ── Parte 3: LSP — Liskov Substitution Principle ────────────
Console.WriteLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("  PARTE 3 — LSP: Liskov Substitution");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

List<IAve> aves = new() { new Aguila(), new Pinguino() };
foreach (var ave in aves)
{
    ave.Moverse();
    ave.Comer();
}

// Solo las aves voladoras vuelan — sin excepciones sorpresa
List<IAveVoladora> voladoras = new() { new Aguila() };
foreach (var v in voladoras)
    v.Volar();

/*
  Preguntas de análisis:
  1. ¿Por qué el pingüino viola LSP?
     Hereda un método Volar() que no puede cumplir, lanzando una
     excepción al sustituir a la clase base Ave.

  2. ¿Qué riesgos genera esto?
     El código que trabaja con Ave espera poder llamar Volar() sin
     problemas. Recibir un Pinguino rompe esa expectativa en tiempo
     de ejecución.

  3. ¿Cómo mejorarías la jerarquía?
     Separando la capacidad de volar en una interfaz opcional
     IAveVoladora, solo implementada por las aves que realmente vuelan.
*/

// ── Parte 4: ISP — Interface Segregation Principle ──────────
Console.WriteLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("  PARTE 4 — ISP: Interface Segregation");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

ILaboral robot   = new Robot();
ILaboral humano  = new Humano();
IBiologico humanoBio = new Humano();

robot.Trabajar();
humano.Trabajar();
humanoBio.Comer();   // El robot nunca llega aquí — correcto

/*
  Preguntas de análisis:
  1. ¿Qué problema presenta esta interfaz?
     Forzar a Robot a implementar Comer() genera código muerto o,
     peor, excepciones en tiempo de ejecución.

  2. ¿Cómo mejora ISP el diseño?
     Las clases solo implementan los métodos que realmente utilizan.
     Interfaces pequeñas y cohesivas son más fáciles de testear
     y de combinar.

  3. ¿Qué ventajas ofrece dividir interfaces?
     Mayor flexibilidad: una clase puede implementar solo lo que
     necesita. Los cambios en una interfaz afectan menos clases.
*/

// ── Parte 5: DIP — Dependency Inversion Principle ───────────
Console.WriteLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("  PARTE 5 — DIP: Dependency Inversion");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

// Cambiar de MySQL a PostgreSQL sin tocar UsuarioService
IBaseDatos baseDatos = new MySQLDatabase();
var servicio = new UsuarioService(baseDatos);
servicio.CrearUsuario();

Console.WriteLine("\n  [Cambiando a PostgreSQL sin modificar UsuarioService...]");
IBaseDatos otraDB = new PostgreSQLDatabase();
var servicio2 = new UsuarioService(otraDB);
servicio2.CrearUsuario();

/*
  Preguntas de análisis:
  1. ¿Por qué el acoplamiento es un problema?
     Si MySQLDatabase cambia su API, UsuarioServiceMalo también debe
     cambiar. Ambas clases están soldadas.

  2. ¿Qué ventajas ofrece depender de abstracciones?
     UsuarioService no sabe ni le importa qué motor de base de datos
     se usa. Puede cambiar en cualquier momento sin tocarlo.

  3. ¿Cómo ayuda DIP en pruebas unitarias?
     En los tests se puede inyectar una IBaseDatos falsa (mock/stub)
     que no toca ningún servidor real, haciendo las pruebas rápidas
     y deterministas.
*/

Console.WriteLine("\n===========================================");
Console.WriteLine("  ✅ Demostración SOLID completada");
Console.WriteLine("===========================================");
