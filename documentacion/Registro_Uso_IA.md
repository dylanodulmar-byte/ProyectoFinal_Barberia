# Registro de Uso de Inteligencia Artificial

## 1. Herramienta utilizada

- **Herramienta:** ChatGPT.
- **Propósito:** Obtener orientación y apoyo durante el desarrollo, revisión, documentación y pruebas del Sistema de Gestión de Barbería.

## 2. Actividades en las que se utilizó

| Actividad | Uso de la inteligencia artificial |
|---|---|
| Desarrollo en C# | Orientación para organizar clases, métodos y responsabilidades. |
| Arquitectura | Apoyo para comprender y organizar las capas DAL, BLL y UI. |
| Base de datos | Orientación sobre Entity Framework Core, SQLite, relaciones y migraciones. |
| Validaciones | Ayuda para revisar reglas de negocio de clientes, productos, citas y pagos. |
| Corrección de errores | Análisis de mensajes de error y orientación para solucionar problemas de compilación y ejecución. |
| Diagramas UML | Orientación para elaborar diagramas de clases y casos de uso con PlantUML. |
| Pruebas | Apoyo para diseñar casos de prueba y documentar sus resultados. |
| Documentación | Ayuda para organizar el README, la matriz de pruebas y este registro. |
| Git y GitHub | Orientación para controlar versiones, crear commits y publicar cambios en el repositorio. |

## 3. Ejemplos de instrucciones utilizadas

Los siguientes son ejemplos representativos de las consultas realizadas:

- «Ayúdame a organizar el proyecto de barbería utilizando las capas DAL, BLL y UI».
- «Revisa este error de Entity Framework Core y explícame cómo solucionarlo».
- «Ayúdame a comprobar que las relaciones de la base de datos protejan la integridad referencial».
- «Explícame paso a paso cómo probar el registro de clientes, productos, citas y pagos».
- «Ayúdame a documentar los resultados de las pruebas realizadas».
- «Revisa los archivos del proyecto y compáralos con los requisitos de la actividad».

## 4. Evaluación de las respuestas

Las respuestas de ChatGPT se utilizaron como orientación técnica. Las sugerencias fueron revisadas y adaptadas según las necesidades del proyecto.

No todas las propuestas se incorporaron automáticamente. Se realizaron ajustes y comprobaciones para verificar que las soluciones fueran compatibles con la aplicación.

El estudiante mantuvo la responsabilidad de revisar el código, ejecutar los comandos y comprobar los resultados.

## 5. Verificación del trabajo

Se realizaron comprobaciones de compilación, ejecución y funcionamiento de las principales operaciones del sistema.

La compilación se verificó mediante el siguiente comando, ejecutado desde la carpeta principal de la solución:

`dotnet build Barberia.slnx`

**Resultado:** compilación completada correctamente, sin errores.

Se ejecutaron y documentaron 16 casos de prueba funcionales, identificados como CP-01 a CP-16, relacionados con registros, consultas, validaciones, citas, pagos, comisiones, reportes, polimorfismo y persistencia.

El caso CP-17 contempla la protección de las relaciones ante eliminaciones. Se verificó la configuración de las restricciones de integridad referencial en el código y las migraciones. La prueba práctica de eliminación queda pendiente de confirmación.

## 6. Aprendizajes obtenidos

Durante el desarrollo se reforzaron los conocimientos sobre:

- Programación orientada a objetos en C#.
- Separación de responsabilidades mediante arquitectura de tres capas.
- Uso de Entity Framework Core y SQLite.
- Relaciones entre entidades y claves foráneas.
- Validaciones y reglas de negocio.
- Pruebas funcionales y corrección de errores.
- Elaboración de diagramas UML.
- Control de versiones con Git y GitHub.

## 7. Declaración de responsabilidad

La inteligencia artificial fue utilizada como herramienta de apoyo y aprendizaje. El estudiante revisó, adaptó y comprobó las soluciones incorporadas al proyecto, y es responsable del trabajo presentado y de explicar su funcionamiento durante la defensa.
