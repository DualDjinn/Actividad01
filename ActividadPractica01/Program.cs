using ActividadPractica01.Services;

var ps = new ProductService();
var bs = new BillService();

while (true)
{
    Console.WriteLine("\n--- CRUD de Facturas ---");
    Console.WriteLine("1. Listar Articulos");
    Console.WriteLine("2. Agregar Articulo");
    Console.WriteLine("3. Editar Articulo");
    Console.WriteLine("4. Eliminar Articulo");
    Console.WriteLine("5. Listar Facturas");
    Console.WriteLine("6. Generar Factura");
    Console.WriteLine("7. Eliminar Facturas");
    Console.WriteLine("8. Salir");
    Console.Write("Seleccione una opción: ");
    var opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            foreach (var p in ps.GetAllProducts())
            {
                Console.WriteLine(p);
            }
            break;
        case "2":
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine();

            Console.Write("Stock actual: ");
            if (!int.TryParse(Console.ReadLine(), out var stockActual))
            {
                Console.WriteLine("Stock actual inválido. Debe ser un número entero.");
                return;
            }

            Console.Write("Stock mínimo: ");
            if (!int.TryParse(Console.ReadLine(), out var stockMinimo))
            {
                Console.WriteLine("Stock mínimo inválido. Debe ser un número entero.");
                return;
            }

            Console.Write("Precio unitario: ");
            if (!decimal.TryParse(Console.ReadLine(), out var precioUnitario))
            {
                Console.WriteLine("Precio inválido. Debe ser un número decimal.");
                return;
            }

            Console.Write("Observaciones: ");
            string observaciones = Console.ReadLine();

            ps.AddProduct(new ActividadPractica01.Domain.Product { Name = nombre, Stock = stockActual, StockMinimo = stockMinimo, Price = precioUnitario, Observation = observaciones });
            Console.WriteLine("Producto agregado.");

            break;
        case "3":
            Console.Write("Codigo del producto a editar: ");
            if (int.TryParse(Console.ReadLine(), out var idEdit))
            {
                var prod = ps.GetProductByCode(idEdit);
                if (prod != null)
                {
                    Console.Write("Nuevo nombre: ");
                    prod.Name = Console.ReadLine();

                    Console.Write("Nuevo stock actual: ");
                    if (!int.TryParse(Console.ReadLine(), out var newActualStock))
                    {
                        Console.WriteLine("Stock actual inválido. Debe ser un número entero.");
                        return;
                    }
                    else
                    {
                        prod.Stock = newActualStock;
                    }

                    Console.Write("Stock mínimo: ");
                    if (!int.TryParse(Console.ReadLine(), out var newMinStock))
                    {
                        Console.WriteLine("Stock mínimo inválido. Debe ser un número entero.");
                        return;
                    }
                    else
                    {
                        prod.StockMinimo = newMinStock;
                    }

                    Console.Write("Precio unitario: ");
                    if (!decimal.TryParse(Console.ReadLine(), out var newPrecioUnitario))
                    {
                        Console.WriteLine("Precio inválido. Debe ser un número decimal.");
                        return;
                    }
                    else
                    {
                        prod.Price = newPrecioUnitario;
                    }

                    Console.Write("Observaciones: ");
                    prod.Observation = Console.ReadLine();

                    ps.AddProduct(prod);
                    Console.WriteLine("Producto actualizado.");
                }
                else
                {
                    Console.WriteLine("Producto no encontrado.");
                }
            }
            else
            {
                Console.WriteLine("ID inválido.");
            }
            break;
        case "4":
            Console.Write("Codigo del producto a eliminar (Inactivo): ");
            if (int.TryParse(Console.ReadLine(), out var idDel))
            {
                if (ps.DeleteProduct(idDel))
                {
                    Console.WriteLine("Producto eliminado.");
                }
                else
                {
                    Console.WriteLine("Producto no encontrado.");
                }
            }
            else
            {
                Console.WriteLine("Codigo inválido.");
            }
            break;
        case "5":
            foreach (var f in bs.GetBills())
            {
                Console.WriteLine(f);
            }
            break;
        case "8":
            return;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}