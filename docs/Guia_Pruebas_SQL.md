# Guía segura para pruebas de integración SQL Server

> **Importante:** las pruebas de integración modifican datos. Utilice una base de datos exclusivamente destinada a pruebas; nunca apunte la cadena de conexión a datos reales de una clínica.

## 1. Preparar una base de datos de pruebas

1. Instale SQL Server local o use una instancia de desarrollo.
2. Haga una copia de `database/Schema.sql`, reemplace `VetCareDB` por `VetCareDB_Test` y ejecútela en SSMS. Así las pruebas nunca tocan la base de la clínica.
3. Configure una cadena de conexión para la instancia de prueba.
4. Para habilitar las pruebas, defina la variable de entorno `VETCARE_TEST_CONNECTION` con esa cadena. Esta opción tiene prioridad sobre `RunIntegrationTests`.

Ejemplo de cadena (autenticación de Windows; ajuste la instancia):

```text
Server=.\SQLEXPRESS;Database=VetCareDB_Test;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;
```

## 2. Ejecutar las pruebas

Desde la carpeta raíz del proyecto:

```powershell
dotnet test VetCare.Tests/VetCare.Tests.csproj --logger "console;verbosity=normal"
```

Para ejecutar en Visual Studio, abra la solución, compile y use el Explorador de pruebas.

## 3. Qué comprueban

- Unitarias: validación de datos, CSV, JSON, idioma, cálculo polimórfico y agenda.
- Integración de archivos: lectura/auditoría del CSV de muestra y exportación CSV.
- Integración SQL: CRUD de clientes, creación transaccional de orden y sincronización de catálogo.

Las pruebas SQL generan datos temporales y procuran limpiarlos al terminar. Si una prueba se interrumpe por un cierre inesperado del proceso, revise los registros de la base de pruebas antes de repetirla.

## 4. Restablecer la base de pruebas

Si se desea restablecer la base con los datos semilla, vuelva a ejecutar `database/Schema.sql` únicamente en la base de pruebas. El script recrea las tablas, por lo que elimina datos existentes en esa base.

## 5. Evidencia

Guarde una captura del Explorador de pruebas donde se vean el número de pruebas aprobadas y las de integración ejecutadas. Si las pruebas de integración están omitidas, la evidencia debe decirlo claramente; no se deben contar como aprobadas.
