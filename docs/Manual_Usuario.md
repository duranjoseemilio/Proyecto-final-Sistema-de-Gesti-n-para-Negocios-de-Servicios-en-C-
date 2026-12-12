---
title: "VetCareManager — Manual de Usuario"
subtitle: "Clínica Veterinaria Huellas · Guía para el personal de recepción · Versión 1.2"
author: "Equipo D"
lang: es-MX
---

# 1. Bienvenida

VetCareManager le ayuda a registrar clientes y mascotas, agendar y dar seguimiento a las órdenes de servicio, mantener el catálogo de servicios e insumos y obtener reportes. Esta guía explica, paso a paso, cómo usar cada pantalla.

# 2. Iniciar la aplicación

1. Verifique que el equipo tenga SQL Server encendido (normalmente inicia solo con Windows).
2. Abra **VetCareManager** desde el menú Inicio o el acceso directo del escritorio.
3. Se muestra la ventana principal con:
   - la **barra de menús** (Archivo, Ver, Herramientas, Ayuda);
   - la **barra de herramientas** (Importar CSV, Exportar CSV, Actualizar, Nueva orden y el selector de **Idioma**);
   - cinco pestañas: **Tablero, Clientes y mascotas, Catálogo, Órdenes de servicio y Configuración**.

# 3. Cambiar el idioma (Español / English)

1. En la barra de herramientas, abra la lista **Idioma** y elija **English** (o **Español**). También puede usar el menú **Ver → Idioma**.
2. Todos los textos cambian **al instante**, sin reiniciar: menús, pestañas, botones, encabezados de tablas, estatus de las órdenes y mensajes emergentes.
3. Para que el idioma elegido sea el predeterminado al abrir la aplicación, cámbielo en **Configuración → Idioma por defecto** y guarde.

# 4. Tablero de órdenes

El tablero muestra las órdenes con un **código de colores**:

| Color | Significado |
|---|---|
| Azul claro | Pendiente |
| Amarillo | En proceso |
| Verde | Finalizada |
| Gris | Cancelada |
| **Rojo** | Urgencia **crítica** que todavía no se atiende (tiene prioridad sobre el color del estatus) |

- Use la lista **Mostrar** (arriba a la derecha) para ver *Activas* (pendientes y en proceso, opción predeterminada), *Todas* o un estatus específico.
- Al seleccionar una fila, el **panel de detalle** muestra cliente, mascota, técnico, fecha, estatus, urgencia, diagnóstico, servicios aplicados y total.
- Botones de acción (sólo se habilitan los permitidos para la orden seleccionada):
  - **Iniciar atención:** Pendiente → En proceso.
  - **Finalizar orden:** En proceso → Finalizada (registra la hora de cierre).
  - **Cancelar orden:** Pendiente o En proceso → Cancelada (pide confirmación).
  - **Reprogramar:** elija la nueva fecha y hora en el selector junto al botón; sólo para órdenes pendientes. El sistema verifica el horario de atención y que el técnico esté libre.
  - **Actualizar tablero** vuelve a leer la información.

# 5. Clientes y mascotas

## 5.1 Registrar o modificar un cliente

1. Presione **Nuevo cliente** para limpiar el formulario (o seleccione un cliente de la tabla para modificarlo).
2. Escriba **Nombre** (obligatorio), Teléfono (mínimo 7 caracteres), Correo y Dirección.
3. Presione **Guardar cliente**.

## 5.2 Buscar

Escriba en **Buscar en tiempo real**: la tabla se filtra por nombre, teléfono o correo mientras escribe. **Enter** busca de inmediato y **Esc** limpia la búsqueda.

## 5.3 Mascotas

1. Seleccione al cliente en la tabla superior; abajo aparecen sus mascotas.
2. Presione **Nueva mascota**, capture nombre, especie, raza y fecha de nacimiento y presione **Guardar mascota**.

## 5.4 Dar de baja

Seleccione el registro y presione **Baja cliente** o **Baja mascota**; confirme. La baja es *lógica*: el registro se conserva con *Activo = No* para no perder el historial, y deja de aparecer en las listas para nuevas órdenes.

# 6. Catálogo, importación y exportación CSV

## 6.1 Importar un catálogo

1. En **Catálogo**, presione **Importar CSV...** (o **Archivo → Importar catálogo CSV...**).
2. Elija un archivo con las columnas `Codigo,Nombre,Categoria,Precio,Tipo,Activo`:
   - **Precio** con punto decimal (por ejemplo `450.00`);
   - **Tipo**: `Estandar`, `Express` o `Garantia`;
   - **Activo**: `1`/`0`, `si`/`no` o `true`/`false`.
   Puede usar `samples\catalogo.csv` (en la carpeta de instalación) como plantilla.
3. Se abre la ventana **Auditoría de importación CSV**:
   - **Arriba:** los registros válidos y si se van a **Insertar** (código nuevo) o **Actualizar** (código existente, se actualiza el precio). Si un código se repite en el archivo, se toma la última fila.
   - **Abajo:** la bitácora con el **número de línea**, el tipo (*Error* en rojo = fila omitida; *Advertencia* en ámbar = fila importada con un valor supuesto) y el contenido original.
4. Presione **Confirmar sincronización** y confirme el resumen. (**Esc** o **Cancelar** no modifica nada.)

## 6.2 Exportar reportes

- **Exportar órdenes cerradas...**: todas las órdenes *Finalizadas* con importes y moneda.
- **Exportar corte del día...**: las órdenes finalizadas hoy y una fila **TOTAL** con subtotal, impuesto y total del día.

Elija la carpeta y el nombre del archivo; al terminar se indica cuántas filas se exportaron. Los archivos se abren en Excel.

# 7. Crear una orden de servicio

1. Vaya a **Órdenes de servicio** (o presione **Nueva orden**).
2. Elija **Cliente**, **Mascota** y **Técnico**, y la **Fecha y hora** de la cita.
3. Elija la **Urgencia** (Normal, Urgente o Crítica) y marque **Cliente con membresía** si aplica. Escriba el **Diagnóstico** y, si desea, **Notas**.
4. En **Servicio o insumo** elija un artículo, escriba la **Cantidad** (sólo números) y presione **Agregar línea**. Si agrega un artículo que ya está en la orden, se suma la cantidad. Para quitar una línea, selecciónela y presione **Quitar línea**.
5. El sistema calcula automáticamente **Subtotal, Impuesto y Total**, aplicando:
   - recargo **Express** y descuento por **Garantía** según el tipo de servicio;
   - recargo por **urgencia crítica**;
   - recargo por **horario** (después de las 18:00 o en fin de semana; se muestra un aviso debajo de la tabla);
   - descuento por **volumen** (5 o más unidades) y por **membresía**.
6. Presione **Validar agenda** para comprobar que la cita está dentro del horario de atención y que el técnico está libre.
7. Presione **Guardar orden**. El sistema vuelve a validar la agenda, guarda la orden y muestra su **folio** (por ejemplo `SO-20261207-003`).

> Si intenta cerrar la aplicación con una orden a medio capturar, el sistema le pedirá confirmación.

# 8. Configuración del negocio

1. Vaya a **Configuración** (o **Herramientas → Configuración...**).
2. Ajuste nombre comercial, impuesto (0.16 = 16 %), horario de apertura y cierre (formato `HH:mm`), moneda, idioma por defecto, recargos, descuentos (0.10 = 10 %), duración de cita y horario nocturno.
3. Presione **Probar conexión** si cambió la cadena de conexión.
4. Presione **Guardar configuración JSON**. Si un dato es inválido, se indica cuál; los cambios correctos se aplican de inmediato a los cálculos y a la agenda.

> Pida al personal de TI que modifique la cadena de conexión; un valor incorrecto impide leer los datos.

# 9. Mensajes frecuentes y cómo resolverlos

| Mensaje | Qué significa | Qué hacer |
|---|---|---|
| *El técnico ya tiene una cita que se traslapa en ese horario.* | Otra orden activa del mismo técnico ocupa ese intervalo. | Cambie la hora o el técnico y valide de nuevo. |
| *La cita debe quedar completa dentro del horario de atención (08:00 a 20:00).* | La cita empieza antes de abrir o termina después de cerrar. | Elija una hora dentro del horario. |
| *La orden requiere un cliente / una mascota / un técnico / al menos un servicio.* | Falta un dato obligatorio. | Complete el campo indicado. |
| *El cambio de estatus no está permitido para esta orden.* | Por ejemplo, finalizar una orden que no se ha iniciado o reabrir una cancelada. | Siga el orden Pendiente → En proceso → Finalizada. |
| *Sólo se pueden reprogramar órdenes pendientes.* | La orden ya se inició o cerró. | No es posible moverla; cree una orden nueva si es necesario. |
| *Otro usuario modificó la orden; el tablero se actualizó.* | Alguien más cambió la orden al mismo tiempo. | Revise el nuevo estatus y repita la acción si procede. |
| *El precio debe ser un número decimal no negativo.* (bitácora CSV) | La fila del archivo tiene un precio inválido. | Corrija la línea indicada y vuelva a importar. |
| *Tipo de servicio desconocido: se importó como Estándar.* | El valor de la columna Tipo no se reconoce. | Si no es correcto, corrija el archivo y vuelva a importar. |
| *No se pudo guardar la información… Pista: …SQL Server* | No hay conexión con la base de datos. | Avise a TI; verifique que SQL Server esté encendido. |
| *Revise los campos obligatorios y los formatos de datos.* | Un campo numérico de Configuración está vacío o mal escrito. | Corrija el valor y guarde de nuevo. |

# 10. Atajos de teclado

| Tecla | Dónde | Acción |
|---|---|---|
| Enter | Buscar clientes | Busca de inmediato |
| Esc | Buscar clientes | Limpia la búsqueda |
| Enter / Esc | Auditoría de importación | Confirmar / Cancelar |
| Sólo números | Cantidad, porcentajes y umbrales | Se ignoran letras y símbolos |
