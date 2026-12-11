# Matriz de Pruebas
## Sistema de Gestión de Barbería

**Proyecto:** Sistema de Gestión de Barbería  
**Tecnología:** C# / .NET / Entity Framework Core / SQLite  
**Arquitectura:** UI - BLL - DAL

## 1. Objetivo

Documentar las pruebas realizadas para comprobar el funcionamiento del sistema, sus validaciones, reglas de negocio y persistencia de datos.

## 2. Casos de prueba

| ID | Módulo | Prueba | Resultado esperado | Estado |
|---|---|---|---|---|
| CP-01 | Clientes | Registrar un cliente con datos válidos | Cliente registrado correctamente | Correcto: Cliente Prueba registrado con ID 3 |
| CP-02 | Clientes | Consultar clientes registrados | Mostrar los clientes existentes | Correcto: se mostró Cliente Prueba y los demás clientes activos |
| CP-03 | Clientes | Desactivar un cliente | Cliente desactivado sin eliminarlo físicamente | Correcto: cliente ID 3 desactivado y ya no aparece en la lista de activos |
| CP-04 | Productos | Registrar un producto válido | Producto guardado correctamente | Correcto: Gel de prueba registrado con ID 4 |
| CP-05 | Productos | Consultar productos | Mostrar los productos registrados | Correcto: Gel de prueba apareció en la lista con sus datos |
| CP-06 | Productos | Registrar consumo superior al inventario | Rechazar la operación por falta de stock | Correcto: rechazó 16 unidades porque solo había 15 disponibles |
| CP-07 | Citas | Registrar una cita con fecha pasada | Rechazar la cita | Correcto: mostró 'La fecha de la cita debe ser futura' |
| CP-08 | Citas | Registrar una cita válida | Guardar la cita correctamente | Correcto: cita registrada para el 23/12/2026 a las 10:00 |
| CP-09 | Citas | Asignar dos citas que se solapen al mismo empleado | Rechazar el conflicto de horario | Correcto: mostró 'El empleado ya tiene otra cita en ese horario' |
| CP-10 | Citas | Cancelar una cita | Cambiar su estado a Cancelada | Correcto: cita 3 cancelada correctamente |
| CP-11 | Pagos | Registrar un pago válido | Guardar el pago correctamente | Correcto: pago de RD$500 registrado |
| CP-12 | Pagos | Registrar un pago superior al precio de la cita | Rechazar el pago | Correcto: el sistema rechazó RD$600 porque la cita cuesta RD$500 |
| CP-13 | Comisiones | Generar comisión de una cita completada | Calcular la comisión correspondiente | Correcto: comisión calculada y registrada para la cita 2 |
| CP-14 | Reportes | Consultar el reporte general | Mostrar cantidades e ingresos registrados | Verificado |
| CP-15 | Polimorfismo | Ejecutar notificaciones por correo y SMS | Ejecutar las implementaciones correspondientes | Verificado |
| CP-16 | Base de datos | Reiniciar la aplicación y consultar registros | Conservar los datos guardados | Correcto: el cliente Pedro Martinez siguió registrado después de reiniciar la aplicación |
| CP-17 | Base de datos | Intentar eliminar un registro relacionado | Proteger la integridad referencial | Correcto: SQLite rechazó eliminar el cliente ID 2 porque tenía dos citas relacionadas. Error FOREIGN KEY constraint failed. La transacción se revirtió y los datos se conservaron |
| CP-18 | Consumos | Registrar y eliminar un consumo de producto | Descontar existencias al registrar y devolverlas al eliminar | Correcto: se registraron 2 unidades del gel de prueba (ID 4), el inventario bajó de 10 a 8 y, al eliminar el consumo ID 1, volvió a 10 unidades |

## 3. Resultados comprobados

### CP-14: Reporte general

Se ejecutó la opción 11 del menú principal.

Resultado observado:
- Clientes activos: 1.
- Empleados activos: 1.
- Total de citas: 3.
- Citas pendientes: 1.
- Citas completadas: 1.
- Citas canceladas: 1.
- Pagos recibidos: 1.
- Total ingresado: RD$500.00.

**Resultado:** Correcto. El reporte presentó las cantidades e ingresos existentes en la base de datos.
### CP-15: Demostración de polimorfismo

Se ejecutó la opción 10 del menú principal.

Resultado observado:
- Correo enviado a cliente@gmail.com: Su cita en la barbería está confirmada.
- SMS enviado a 8095551234: Su cita en la barbería está confirmada.

**Resultado:** Correcto. Se ejecutó el método sobrescrito Enviar mediante referencias del tipo abstracto Notificacion.

### CP-18: Registro y eliminación de consumo

Se registró un consumo de 2 unidades del producto Gel de prueba (ID 4), asociado a la cita ID 3.

Resultados observados:
- Existencia inicial: 10 unidades.
- Después de registrar el consumo: 8 unidades.
- Se eliminó el consumo registrado (ID 1).
- Después de eliminarlo: 10 unidades.

**Resultado:** Correcto. El sistema descontó las existencias al registrar el consumo y las restauró al eliminarlo.

## 4. Registro de errores encontrados y corregidos

A continuación se documenta un inconveniente encontrado durante la preparación de la solución y la forma en que fue resuelto.

| Error | Descripción | Solución aplicada | Verificación |
|---|---|---|---|
| Archivo de solución | La solución del proyecto no estaba disponible con el nombre Barberia.sln | Se trabajó con el archivo de solución Barberia.slnx generado por Visual Studio | Se comprobó que la solución compilara correctamente con dotnet build |
| Persistencia de consumos | El inventario y el registro del consumo se guardaban mediante operaciones separadas | Se modificó la lógica para guardar ambos cambios mediante el mismo contexto y una sola operación SaveChanges() | Compilación correcta y prueba funcional de registro, eliminación y restauración del inventario |

## 5. Conclusión

La matriz documenta las pruebas funcionales realizadas, las validaciones de negocio, las operaciones principales y la persistencia de datos. También se comprobó en tiempo de ejecución que SQLite aplica las restricciones de integridad referencial y evita eliminar registros que tienen relaciones dependientes.
















