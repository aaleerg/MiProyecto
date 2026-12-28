using System;
using System.Collections;

//=======================================
// 1. Catalogo con arrays
//=======================================
string[] nombresServicios = { "Formateo y Sistema Operativo", "Limpieza de Disco", "Diagnóstico de hardware" };
double[] preciosServicios = { 40.00, 25.00, 15.00 };

string[] nombresExtras = { "Backup de datos", "Licencia Anticçvirus", "Cambio de pasta térmica" };
double[] preciosExtras = { 15.00, 20.00, 10.00 };

string [] nombresModalidades = { "Normal", "Urgente" };
double [] suplementosModalidades = { 0.00, 20.00 };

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
            int idcModalidad = SeleccionarCatalogo("Tipo de atención", nombresModalidades, suplementosModalidades);

            string motivoUrgencia = "Estandar";
            if (idcModalidad == 1)
            {
                motivoUrgencia = LeerTextoObligatorio("Motivo de la urgencia: ");
            }

            ArrayList extrasSeleccionados = GestionarExtras(nombresExtras, preciosExtras);

            Console.WriteLine($"\n[Prueba Dia 1] Cliente: {cliente} | Servicio: {nombresServicios[idxServicio]} | Modalidad: {nombresModalidades[idcModalidad]} | Extras elegidos: {extrasSeleccionados.Count}");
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
            Console.WriteLine($"-> Extras seleccionados actualmente: {seleccionados.Count}");
        }
    } while (opcion != nombresExtras.Length + 1);

    return seleccionados;
}
