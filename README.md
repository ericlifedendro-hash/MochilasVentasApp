# MochilasVentasApp 2.0

Reconstrucción independiente de la aplicación original, con identidad visual inspirada en BoxFlow (Green Apex). Tema oscuro, acento verde lima, navegación lateral y diseño adaptable. Los modelos y las reglas se han reconstruido a partir de la descripción funcional, no de los archivos originales.

## Requisitos y ejecución (Windows)

- SDK de .NET 10 (Visual Studio con soporte para .NET 10 y carga de trabajo **Desarrollo de ASP.NET y web**; también funciona por terminal con el SDK sin Visual Studio).
- Internet para la primera restauración de NuGet. EF Core SQLite 10.0.14 y QuestPDF 2026.9.2. Verifica que el uso de QuestPDF cumpla sus condiciones de licencia Community; si no, usa la licencia aplicable.
- Extrae todo el ZIP. Abre `MochilasVentasApp/MochilasVentasApp.csproj` en Visual Studio, selecciona el perfil MochilasVentasApp y ejecuta con F5 o Ctrl+F5.

Alternativa desde PowerShell, situado dentro de la carpeta extraída `MochilasVentasApp_2.0`:

```powershell
cd MochilasVentasApp
dotnet --list-sdks
dotnet restore
dotnet build
dotnet run
```

Abre http://localhost:5080. El proyecto está pensado para uso local, no incorpora autenticación ni autorización y no debe exponerse a Internet. Si el puerto está ocupado, cambia applicationUrl en Properties/launchSettings.json.

## Datos y demostración

En la primera ejecución se crea `MochilasVentasApp/App_Data/mochilas-v2.db` mediante EnsureCreated. **No uses ni reemplaces tu base de datos anterior:** el esquema original no está disponible y no se ha implementado una migración. La base se crea vacía. Registra primero clientes y productos y después ventas.

Para ver datos ficticios, cambia `Demo:Enabled` a `true` en `appsettings.json` antes de iniciar por primera vez (o con la base vacía). No actives la demostración en la base de producción. El generador no agrega datos a una base no vacía. Para probar con una base nueva, detén la aplicación, conserva una copia de la carpeta App_Data y mueve la base fuera del proyecto antes de iniciar de nuevo. Para respaldar, detén la aplicación y copia la carpeta App_Data completa. Los cambios de esquema requerirán una estrategia de migraciones; EnsureCreated solo crea bases nuevas.

## Funciones implementadas en código

- Inicio: ventas del mes, importe de ventas de ese mes marcadas como pagadas, saldo pendiente de todo el historial, existencias, gráfica de los últimos siete días, estado de pagos, ventas recientes, productos más vendidos y alertas de inventario bajo.
- Clientes: alta, edición, eliminación si no tiene ventas asociadas, búsqueda, orden por nombre, historial y saldo pendiente.
- Inventario: alta, edición, eliminación si no tiene referencias, precio, categoría, stock y stock mínimo. La edición de stock es un ajuste manual de unidades; no lleva bitácora de movimientos.
- Ventas: cliente existente, múltiples productos, cantidades, descuento porcentual 0–100, total MXN, pago completo o pendiente (sin pagos parciales), filtros y orden, totales filtrados. Cambio de pago directamente desde tabla; edición de detalle en formulario. La fecha es la fecha local de registro. El precio de cada línea existente se conserva cuando se edita una venta; los nuevos productos toman su precio vigente. Al eliminar se devuelve stock; al editar se recalcula el stock dentro de una transacción. El servidor valida reglas y calcula el total, aunque se manipule JavaScript.
- Reportes diario, semanal (lunes a domingo), mensual y anual: fecha de referencia, ventas, total, cobrado, pendiente y PDF. La fecha del reporte corresponde a la fecha de venta, no al día de cobro; el estado refleja el estado actual.
- Estilos propios, iconos SVG locales, gráficas CSS, sin necesidad de CDN ni Bootstrap/Chart.js. Tipografía usa Inter si está instalada, y Segoe UI/Arial como alternativas.

## Estructura

```text
MochilasVentasApp/
  Data/                 DbContext y generador de demostración
  Models/               Entidades e inputs
  Services/             Reglas de ventas y existencias
  Pages/                Razor Pages y layout común
  wwwroot/css/          Tema y adaptación responsiva
  wwwroot/js/           Menú y formulario dinámico de ventas
  App_Data/             Base local (se genera al iniciar)
```

## Pruebas de aceptación pendientes de ejecutar en .NET

| Caso | Resultado esperado |
|---|---|
| Crear cliente y dos productos: A $350 stock 10, B $450 stock 5 | Aparecen en sus listas |
| Crear venta de 2 A y 1 B, descuento 10%, pendiente | Subtotal $1,150; total $1,035; stock A=8 B=4 |
| Editar venta a 3 A y 1 B | Stock A=7 B=4; total $1,350 con 10% de descuento |
| Intentar 11 A | Rechazo; stock y venta sin cambios |
| Intentar agregar A dos veces | Rechazo por producto duplicado |
| Cambiar precio de A y consultar venta previa | La línea conserva $350 |
| Marcar pagada desde la lista | Estado y resumen pendientes cambian |
| Filtrar por cliente/fecha/pago | Totales coinciden con filas filtradas |
| Generar reporte de hoy en PDF | Folio, cliente, importe y estado correctos |
| Eliminar cliente/producto con ventas | Rechazo para conservar integridad |
| Eliminar venta | Existencias A=10 B=5, venta removida |
| Reiniciar aplicación | Datos persistentes |
| Reducir ventana a 390 px | Menú desplegable; tablas desplazables |

## Estado de entrega

Se ha generado el código de una reconstrucción, no una copia exacta ni una migración. Se verificó sintaxis JavaScript, se comprobó la maqueta HTML en Chromium y se revisó la estructura de archivos; el entorno de creación no tiene SDK .NET, por lo que no se ha compilado, ejecutado ni probado EF/QuestPDF. Ejecuta los casos anteriores antes de usar datos reales. No incluye autenticación, pagos parciales, exportación Excel, bitácora de inventario, importación de la base antigua ni editor de imágenes.

La carpeta `VistaPrevia` contiene una maqueta HTML del inicio con datos ficticios. No es la aplicación ejecutándose.

## Git

Antes de publicar, verifica que `App_Data/` esté ignorado y no incluyas datos de clientes.

```text
feat: reconstruir sistema de ventas y aplicar interfaz oscura v2
```
