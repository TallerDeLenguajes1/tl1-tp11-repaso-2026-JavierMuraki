using System.Text.Json;
using Productos;

// Leer el archivo productos1.json"
Console.WriteLine("Leyendo productos1.json");
string ContenidoJSON = File.ReadAllText("productos1.json");
Console.WriteLine("Deserializando JSON");
List<Producto>? ListaProductos = JsonSerializer.Deserialize<List<Producto>>(ContenidoJSON);

if (ListaProductos != null) { // Verificamos que existal a lista de productos
    Console.WriteLine("Creando lista simplificada");
    List<ProductoSimplificado> ListaPSimplificados = new List<ProductoSimplificado>();

    Console.WriteLine("Modificando datos");
    foreach (Producto P in ListaProductos) {
        P.ValorTotalStock = P.Precio * P.Stock;
        P.NecesitaRepo = P.Stock < 3;
        Console.WriteLine($"Se modifico {P.Nombre}");

        ListaPSimplificados.Add(new ProductoSimplificado() {
            Nombre = P.Nombre,
            ValorTotalStock = P.ValorTotalStock,
            NecesitaRepo = P.NecesitaRepo
        });
        Console.WriteLine($"Producto {P.Nombre} guardado en una lista simplificada");
    }

    Console.WriteLine("Serializando Productos Simplificado");
    string JSONPSimplificados = JsonSerializer.Serialize<List<ProductoSimplificado>>(ListaPSimplificados);
    Console.WriteLine("Guardando JSON de Productos Simplificados en Reporte.json");
    File.WriteAllText("Reporte.json", JSONPSimplificados);
    Console.WriteLine("Tarea Completada!");
} else {
    Console.WriteLine("No se pudo interpretar productos1.json");
}
