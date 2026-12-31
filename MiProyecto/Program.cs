using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

//=======================================
// 1. Catalogo con arrays
//=======================================
string[] nombresServicios = { "Formateo y Sistema Operativo", "Limpieza de Disco", "Diagnóstico de hardware" };
double[] preciosServicios = { 40.00, 25.00, 15.00 };

string[] nombresExtras = { "Backup de datos", "Licencia Anticvirus", "Cambio de pasta térmica" };
double[] preciosExtras = { 15.00, 20.00, 10.00 };

string [] nombresModalidades = { "Normal", "Urgente" };
double [] suplementosModalidades = { 0.00, 20.00 };

List<int> listaNumerosOP = new List<int>();
List<string> listaClientes = new List<string>();
List<double> listaTotales = new List<double>();

Dictionary<int, string> justificantes = new Dictionary<int, string>();

int[,] matrizActividad = new int[nombresServicios.Length, nombresModalidades.Length];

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

            if (ConfirmarOperacion("¿Deseas confirmar esta operacion y proceder al cobro? (S/N): "))
            {

                double dineroEntregado = ValidarPago(totalPagar);
                double cambio = dineroEntregado - totalPagar;

                contadorOperaciones++;
                string ticket = GenerarJustificante(contadorOperaciones, cliente, nombresServicios[idxServicio], preciosServicios[idxServicio], extrasSeleccionados, nombresExtras, preciosExtras, descuento, nombresModalidades[idxModalidad], motivoUrgencia, suplementosModalidades[idxModalidad], totalPagar, dineroEntregado, cambio);

                listaNumerosOP.Add(contadorOperaciones);
                listaClientes.Add(cliente);  
                listaTotales.Add(totalPagar);
                justificantes.Add(contadorOperaciones, ticket);
                matrizActividad[idxServicio, idxModalidad]++;

                Console.WriteLine(ticket);
            }
            else
            {
                Console.WriteLine("\nOperacion cancelada. No se ha registrado ningun dato en la sesion.");
            }
            break;

        case 2:
            MostrarResumenSesion(listaClientes, listaTotales);
            break;

        case 3:
            ConsultarHistorial(listaNumerosOP, listaClientes, listaTotales, justificantes);
            break;

        case 4:
            MostrarInformeActividad(matrizActividad, nombresServicios, nombresModalidades);
            break;

        case 0:
            MostrarCierreSesion(listaNumerosOP.Count, listaTotales);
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

static void MostrarDesglosePrevio(string cliente, string servicio, double precioServ, ArrayList extras, string[] nomExtras, double[] preExtras, double descuento, string modalidad, double suplemento, double total)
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
    Console.WriteLine($"Modalidad ({modalidad}): + {suplemento:F2} €");
    Console.WriteLine($"TOTAL A PAGAR: {total:F2} €");
}

static bool ConfirmarOperacion(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        string resp = Console.ReadLine()!.Trim().ToUpper();
        if (resp == "S") return true;
        if (resp == "N") return false;
        Console.WriteLine("Error: Responde únicamente con 'S' (Sí) o 'N' (No).");
    }
}

static double ValidarPago(double totalPagar)
{
    double entregado = 0;
    while (entregado < totalPagar)
    {
        Console.Write("Introduce el importe entregado por el cliente (€): ");
        string entrada = Console.ReadLine()!.Trim().Replace('.', ',');
        if (!double.TryParse(entrada, out entregado) || entregado < totalPagar)
        {
            Console.WriteLine($"Error: Importe insuficiente. Debe cubrir al menos {totalPagar:F2} €.");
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

static void MostrarResumenSesion(List<string> clientes, List<double> totales)
{
    Console.WriteLine("\n--- RESUMEN DE LA SESIÓN ---");
    if (totales.Count == 0)
    {
        Console.WriteLine("Todavia no se ha realizado ninguna operación.");
        return;
    }

    double suma = 0;
    double maxImporte = totales[0];
    int indiceMax = 0;

    for (int i = 0; i < totales.Count; i++)
    {
        suma += totales[i];
        if (totales[i] > maxImporte)
        {
            maxImporte = totales[i];
            indiceMax = i;
        }
    }

    double media = suma / totales.Count;
    Console.WriteLine($"Operaciones confirmadas: {totales.Count}");
    Console.WriteLine($"Recaudacion total: {suma:F2} €");
    Console.WriteLine($"Importe medio: {media:F2} €");
    Console.WriteLine($"Operacion mas cara: {maxImporte:F2} € (Cliente: {clientes[indiceMax]})");
}

static void ConsultarHistorial(List<int> numeros, List<string> clientes, List<double> totales, Dictionary<int, string> justificantes)
{
    Console.WriteLine("\n--- HISTORIAL DE OPERACIONES ---");
    if (numeros.Count == 0)
    {
        Console.WriteLine("No hay operaciones registradas en esta sesion.");
        return;
    }

    for (int i = 0; i < numeros.Count; i++)
    {
        Console.WriteLine($"Op. #{numeros[i]} | Cliente: {clientes[i]} | Total: {totales[i]:F2} €");  
    }


    int opcionSubmenu;
    do
    {
        Console.WriteLine("\n1. Consultar justificante por nº de operacion");
        Console.WriteLine("2. Filtrar operaciones por nombre de cliente");
        Console.WriteLine("0. Volver al menu principal");
        opcionSubmenu = LeerOpcion("Elige una opcion (0-2: ", 0, 2);

        if (opcionSubmenu == 1)
        {
            Console.Write("Introduce el nº de operacion: ");
            if (int.TryParse(Console.ReadLine(), out int numBuscado))
            {
                if (justificantes.ContainsKey(numBuscado))
                {
                    Console.WriteLine(justificantes[numBuscado]);
                }
                else
                {
                    Console.WriteLine($"Aviso: No existe ninguna operacion con el numero {numBuscado}.");
                }
            }
            else
            {
                Console.WriteLine("Error: Debes introducir un numero entero.");
            }
        }
        else if (opcionSubmenu == 2)
        {
            string busqueda = LeerTextoObligatorio("Introduce el nombre (o parte) del cliente a buscar");
            bool encontrado = false;
            for (int i = 0; i < clientes.Count; i++)
            {
                if (clientes[i].Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"-> Op. #{numeros[i]} | Cliente: {clientes[i]} | Total: {totales[i]:F2} €");
                    encontrado = true;
                }
            }
            if (!encontrado)
            {
                Console.WriteLine("No se encontraron operaciones para ese cliente.");
            }
        }
    } while (opcionSubmenu != 0);
}

static void MostrarInformeActividad(int[,] matriz, string[] servicios, string[] modalidades)
{
    Console.WriteLine("\n--- INFORME DE ACTIVIDAD POR SERVICIO Y MODALIDAD ---");
    int [] totalPorModalidad = new int [modalidades.Length];
    int totalGeneral = 0;

    Console.Write("Servicio".PadRight(32));
    for (int c = 0; c < modalidades.Length; c++)
    {
        Console.Write(modalidades[c].PadRight(12));
    }
    Console.WriteLine("TOTAL");

    for (int f = 0; f < matriz.GetLength(0); f++)
    {
        Console.Write(servicios[f].PadRight(32));
        int sumaFila = 0;

        for (int c = 0; c < matriz.GetLength(1); c++)
        {
            int valor = matriz[f, c];
            Console.Write(valor.ToString().PadRight(12));
            sumaFila += valor;
            totalPorModalidad[c] += valor;
            totalGeneral += valor;
        }
        Console.WriteLine(sumaFila);
    }
    Console.Write("TOTAL MODALIDAD".PadRight(32));
    for (int c = 0; c < modalidades.Length; c++)
    {
        Console.Write(totalPorModalidad[c].ToString().PadRight(12));
    }
    Console.WriteLine(totalGeneral);
}

static void MostrarCierreSesion(int totalOps, List<double> totales)
{
    double recaudacion = 0;
    for (int i = 0; i < totales.Count; i++)
    {
        recaudacion += totales[i];
    }

    Console.WriteLine("\nCerrando aplicacion...");
    Console.WriteLine($"Resumen final -> Operaciones: {totalOps} | Ingresos Totales: {recaudacion:F2} €");
    Console.WriteLine("¡Gracias por utilizar el Taller de Informatica!");
}

