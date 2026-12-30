using System;
using System.Collections;

//=======================================
// 1. Catalogo con arrays
//=======================================
string[] nombresServicios = { "Formateo y Sistema Operativo", "Limpieza de Disco", "Diagnóstico de hardware" };
double[] preciosServicios = { 40.00, 25.00, 15.00 };

string[] nombresExtras = { "Backup de datos", "Licencia Anticvirus", "Cambio de pasta térmica" };
double[] preciosExtras = { 15.00, 20.00, 10.00 };

string [] nombresModalidades = { "Normal", "Urgente" };
double [] suplementosModalidades = { 0.00, 20.00 };

int contadorOperaciones = 0;
int opcionMenu;

//=======================================
// 2. Bucle del menu
//=======================================
do
{
    MostrarMenuPrincipal();
    opcionMenu = LeerOpcion("Seleccione una opcion (0-4): ", 0, 4);

    switch (opcionMenu)
    {
        case 1:
            string cliente =LeerTextoObligatorio("Introduce el nombre del cliente: ");
            int idxServicio = SeleccionarCatalogo("SERVICIOS PRINCIPALES", nombresServicios,preciosServicios);
            int idxModalidad = SeleccionarCatalogo("Tipo de atención", nombresModalidades, suplementosModalidades);

            string motivoUrgencia = "Estandar";
            if (idxModalidad == 1)
            {
                motivoUrgencia = LeerTextoObligatorio("Motivo de la urgencia: ");
            }

            ArrayList extrasSeleccionados = GestionarExtras(nombresExtras, preciosExtras);


            double subtotalExtras = CalcularTotalExtras(extrasSeleccionados, preciosExtras);
            double descuento = CalcularDescuento(preciosServicios[idxServicio] + subtotalExtras);
            double totalPagar = CalcularTotalFinal(preciosServicios[idxServicio], subtotalExtras, descuento, suplementosModalidades[idxModalidad]);

            MostrarDesglosePrevio(cliente, nombresServicios[idxServicio], preciosServicios[idxServicio], extrasSeleccionados,nombresExtras, preciosExtras,descuento, nombresModalidades[idxModalidad], suplementosModalidades[idxModalidad], totalPagar);

            double dineroEntregado = ValidarPago(totalPagar);
            double cambio = dineroEntregado - totalPagar;

            contadorOperaciones++;
            string ticket = GenerarJustificante(contadorOperaciones, cliente, nombresServicios[idxServicio], preciosServicios[idxServicio], extrasSeleccionados, nombresExtras, preciosExtras, descuento, nombresModalidades[idxModalidad], motivoUrgencia, suplementosModalidades[idxModalidad], totalPagar, dineroEntregado, cambio);

            Console.WriteLine(ticket);
            break;

        case 2:
        case 3:
        case 4:
            Console.WriteLine("Opción en construcción...");
            break;
        case 0:
            Console.WriteLine("\nSaliendo del programa...");
            break;
    }

} while (opcionMenu != 0);

//=======================================
// 3. MEtodos Estaticos
//=======================================
static void MostrarMenuPrincipal()
{
    Console.WriteLine("\n=================================");
    Console.WriteLine("       TALLER INFORMATICA");
    Console.WriteLine("=================================");
    Console.WriteLine("1. Nueva operación");
    Console.WriteLine("2. Resumen de la sesion (CAJA)");
    Console.WriteLine("3. Historial y busqueda de tickets");
    Console.WriteLine("4. Informe de actividad");
    Console.WriteLine("0. Salir");
}
static string LeerTextoObligatorio(string mensaje)
{
    string texto = "";
    while (texto.Trim() == "")
    {
        Console.Write(mensaje);
        texto = Console.ReadLine()!;
        if (texto.Trim() == "")
        {
            Console.WriteLine("Error: Debe introducir un texto no vacío.");
        }
    }
    return texto.Trim();
}

static int LeerOpcion(string mensaje, int min, int max)
{
    int opcion;
    while (true)
    {
        Console.Write(mensaje);
        if (int.TryParse(Console.ReadLine(), out opcion) && opcion >= min && opcion <= max)
        {
            return opcion;
        }
        Console.WriteLine($"Error: Introduce un numero valido entre {min} y {max}.");
    }
}

static int SeleccionarCatalogo(string titulo, string[] nombres, double[] precios)
{
    Console.WriteLine($"\n--- {titulo} ---");
    for (int i = 0; i < nombres.Length; i ++)
    {
        Console.WriteLine($"{i + 1}. {nombres[i]} ({precios[i]:F2} €)");
    }
    int seleccion = LeerOpcion($"Elige una opcion (1-{nombres.Length}): ", 1, nombres.Length);
    return seleccion - 1;
}
static ArrayList GestionarExtras(string[] nombresExtras, double[] preciosExtras)
{
    ArrayList seleccionados = new ArrayList();
    int opcion;
    do
    {
        Console.WriteLine("\n--- EXTRAS (Añadir o quitar) ---");
        for (int i = 0; i < nombresExtras.Length; i++)
        {
            string estado = seleccionados.Contains(i) ? "[AÑADIDO]" : "";
            Console.WriteLine($"{i + 1}. {nombresExtras[i]} ({preciosExtras[i]:F2} €) {estado}");
        }
        Console.WriteLine($"{nombresExtras.Length + 1}. Terminar seleccion de extras");

        opcion = LeerOpcion($"Elige una opcion (1-{nombresExtras.Length + 1}): ", 1, nombresExtras.Length + 1);

        if (opcion <= nombresExtras.Length)
        {
            int indiceExtra = opcion - 1;
            if (seleccionados.Contains(indiceExtra))
            {
                seleccionados.Remove(indiceExtra);
                Console.WriteLine($"Quitado: {nombresExtras[indiceExtra]}");
            }
            else
            {
                seleccionados.Add(indiceExtra);
                Console.WriteLine($"Añadido: {nombresExtras[indiceExtra]}");
            }
            double totalProv = CalcularTotalExtras(seleccionados, preciosExtras);
            Console.WriteLine($"-> Extras seleccionados actualmente: {seleccionados.Count} | Subtotal extras: {totalProv:F2} €");
        }
    } while (opcion != nombresExtras.Length + 1);

    return seleccionados;
}
static double CalcularTotalExtras(ArrayList seleccionados, double[] preciosExtras)
{
    double suma = 0;
    foreach (object item in seleccionados)
    {
        int idx = (int)item;
        suma += preciosExtras[idx];
    }
    return suma;
}

static double CalcularDescuento(double subtotal)
{
    if (subtotal > 50.00)
    {
        return subtotal * 0.10;
    }
    return 0.00;
}
static double CalcularTotalFinal(double precioBase, double totalExtras, double descuento, double suplemento)
{
    double total = (precioBase + totalExtras - descuento) + suplemento;
    return total < 0 ? 0 : total;
}

static void MostrarDesglosePrevio(string cliente, string servicio, double precioServ, ArrayList extras, string[] nomExtras, double[] preExtras, double descuento, string modalidad, double sumplemento, double total)
{
    Console.WriteLine("\n--- DESGLOSE PREVIO A CONFIRMACION ---");
    Console.WriteLine($"Cliente: {cliente}");
    Console.WriteLine($"Servicio: {servicio} -> {precioServ:F2} €");
    if (extras.Count > 0)
    {
        foreach (int idx in extras)
        {
            Console.WriteLine($" + Extra: {nomExtras[idx]} -> {preExtras[idx]:F2} €");
        }
    }
    if (descuento > 0)
    {
        Console.WriteLine($"Descuento (10% por superar 50€): -{descuento:F2} €");
    }
    Console.WriteLine($"Modalidad ({modalidad}): + {sumplemento:F2} €");
    Console.WriteLine($"TOTAL A PAGAR: {total:F2} €");
}

static double ValidarPago(double totalPagar)
{
    double entregado = 0;
    while (entregado < totalPagar)
    {
        Console.Write("Introduce el importe entregado por el cliente: ");
        if (!double.TryParse(Console.ReadLine(), out entregado) || entregado < totalPagar)
        {
            Console.WriteLine($"Error: Importe insuficiente. Debe ser al menos {totalPagar:F2} €.");
            entregado = 0;
        }
    }
    return entregado;
}

static string GenerarJustificante(int num0p, string cliente, string servicio, double precioServ, ArrayList extras, string[] nomExtras, double[] preExtras, double descuento, string modalidad, string motivo, double suplemento, double total, double entregado, double cambio)
{
    string texto = "\n========================================\n";
    texto += $"               TICKET DE PAGO Nº {num0p}\n";
    texto += "========================================\n";
    texto += $"Cliente: {cliente}\n";
    texto += $"Atencion: {modalidad} ({motivo})\n";
    texto += $"Servicio: {servicio} \t {precioServ:F2} €\n";

    if (extras.Count > 0)
    {
        foreach (int idx in extras)
        {
            texto += $"Extra: {nomExtras[idx]} \t {preExtras[idx]:F2} €\n";
        }
    }
    else
    {
        texto += "Extras: Ninguno\n";
    }
    if (descuento > 0)
    {
        texto += $"Descuento (10%): \t -{descuento:F2} €\n";
    }
    if (suplemento > 0)
    {
        texto += $"Suplemento urgencia: \t +{suplemento:F2} €\n";
    }

    texto += "----------------------------------------\n";
    texto += $"TOTAL A PAGAR:\t\t\t {total:F2} €\n";
    texto += $"Entregado:\t\t {entregado:F2} €\n";
    texto += $"Cambio: \t\t {cambio:F2} €\n";
    texto += "========================================\n";
    return texto;
}