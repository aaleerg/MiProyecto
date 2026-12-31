# Taller de Informática - Gestión de Operaciones (UT3)

Aplicación de consola en C# (.NET) para gestionar reparaciones y servicios informáticos mediante programación modular y estructuras de datos en memoria.

## Funcionalidades
- **Nueva operación:** Selección de servicio, modalidad (Normal o Urgente con motivo) y extras sin duplicados (`ArrayList`), con confirmación previa `S/N`.
- **Cálculo y cobro:** Descuento automático del 10 % en subtotales superiores a 50,00 €, suplemento de urgencia (+20,00 €), validación de pago y emisión de ticket.
- **Resumen de la sesión:** Operaciones confirmadas, recaudación total, importe medio y venta máxima (`List<T>`).
- **Historial y búsqueda:** Listado cronológico, filtrado por cliente y recuperación de tickets originales (`Dictionary<int, string>`).
- **Informe de actividad:** Tabla cruzada por servicio y modalidad mediante matriz bidimensional (`int[,]`).

## Ejecución
1. Tener instalado el **SDK de .NET**.
2. Situarse en la carpeta del proyecto (`cd MiProyecto`) y ejecutar:
dotnet run
