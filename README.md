# Solución del Laboratorio de Calidad de Software

**Estudiante:** Jefferson Rosas Chambilla

## Descripción del Proyecto

Este repositorio contiene la solución completa para el laboratorio, que consiste en una aplicación de consola en .NET para calcular los costos de envío utilizando diferentes tipos de transporte. El proyecto demuestra la aplicación del patrón de diseño **Factory Method**, la implementación de **pruebas unitarias** y **pruebas BDD**, y la configuración de un flujo de trabajo de **Integración Continua (CI)** con GitHub Actions.

## 1. Estructura del Proyecto

La solución está organizada en los siguientes proyectos para mantener una arquitectura limpia y modular:

*   `TransportLibrary/`: Biblioteca de clases que contiene toda la lógica de negocio principal, incluyendo las interfaces, las clases de transporte y las fábricas.
*   `Transport.Tests/`: Proyecto de pruebas unitarias que utiliza **MSTest** para verificar el correcto funcionamiento de los componentes individuales de `TransportLibrary`.
*   `Transport.Tests.Bdd/`: Proyecto de pruebas BDD (Behavior-Driven Development) que utiliza **SpecFlow** para validar el comportamiento del sistema desde la perspectiva del usuario.

## 2. Funcionamiento de la Aplicación

El núcleo de la aplicación se basa en el patrón **Factory Method** para la creación de objetos de transporte.

1.  **`ITransport` (Interfaz):** Define el contrato `GetDeliveryCost(int distance)`, asegurando que todas las clases de transporte tengan un método para calcular el costo.
2.  **Clases de Transporte (`Truck`, `Ship`, `Airbus`):** Implementan `ITransport` y proveen una lógica de cálculo de costo específica según el medio de transporte.
3.  **`TransportFactory` (Clase Abstracta):** Actúa como la base para las fábricas concretas.
4.  **Fábricas Concretas (`TruckFactory`, `ShipFactory`, `AirbusFactory`):** Heredan de `TransportFactory` y se encargan de instanciar y devolver el tipo de transporte correspondiente. Esto permite crear objetos de transporte sin exponer la lógica de creación al cliente.

## 3. Pruebas Implementadas

Se implementaron dos tipos de pruebas para asegurar la calidad y el correcto funcionamiento de la aplicación.

### Pruebas Unitarias (`Transport.Tests`)

Se crearon pruebas unitarias con **MSTest** para cubrir los siguientes aspectos:

*   **Cálculo de Costo:** Se verifica que el método `GetDeliveryCost` devuelva el valor correcto para cada tipo de transporte.
*   **Creación en Fábricas:** Se asegura que cada fábrica (`TruckFactory`, `ShipFactory`, etc.) cree el tipo de objeto `ITransport` esperado.

Estas pruebas garantizan que cada unidad de código funcione correctamente y ayudan a alcanzar el objetivo de cobertura de código del 80%.

### Pruebas BDD (`Transport.Tests.Bdd`)

Se utilizaron **SpecFlow** y **Gherkin** para crear pruebas de comportamiento que son fáciles de entender para perfiles no técnicos.

*   **`TransportCost.feature`:** Define los escenarios de prueba en un formato legible (`Given/When/Then`).
*   **`TransportCostStepDefinitions.cs`:** Contiene el código C# que ejecuta los pasos definidos en el archivo de características, interactuando con la lógica de la aplicación y verificando los resultados.

## 4. Automatización con GitHub Actions (CI)

Se ha configurado un flujo de trabajo de Integración Continua en el archivo `.github/workflows/dotnet.yml`. Este flujo se activa con cada `push` o `pull request` a la rama `main` y realiza las siguientes acciones:

1.  **Configura el entorno de .NET.**
2.  **Restaura las dependencias** del proyecto.
3.  **Compila la solución** para verificar que no haya errores.
4.  **Ejecuta todas las pruebas** (unitarias y BDD).
5.  **Genera un informe de cobertura de código** utilizando `coverlet`.
6.  **Publica el informe de cobertura** como un artefacto en GitHub Actions, lo que permite su posterior análisis y visualización (por ejemplo, en GitHub Pages).

Este pipeline de CI/CD automatiza el proceso de validación del código, asegurando que cada cambio sea probado antes de ser integrado, manteniendo así la alta calidad del software.
