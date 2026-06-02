# SolidShopDemo

## Descripcion
SolidShopDemo es un proyecto academico en ASP.NET Core MVC creado para estudiar principios SOLID mediante errores intencionales de diseño. La aplicacion simula pedidos, pagos y notificaciones usando datos en memoria, sin base de datos real y sin autenticacion.

## Requisitos
Instalar .NET 10 SDK en la maquina donde se vaya a compilar y ejecutar el proyecto.

## Comandos de ejecucion
```bash
dotnet restore
dotnet build
dotnet run
```

## Ruta principal
Al ejecutar el proyecto, abrir en el navegador la URL mostrada por consola, normalmente:

- `https://localhost:xxxx`
- `http://localhost:xxxx`

## Que debe revisar el estudiante

| Principio | Archivo donde revisar | Problema esperado | Pregunta guia |
|---|---|---|---|
| SRP | `Services/OrderService.cs` | Demasiadas responsabilidades en una sola clase. | ?Cuantas razones diferentes tiene esta clase para cambiar? |
| OCP | `Services/OrderService.cs` | Uso de `switch` o `if` para metodos de pago. | ?Que pasa si manana se agrega pago con criptomoneda? |
| LSP | `Payments/PaymentMethod.cs` | Una clase hija rompe el comportamiento esperado de la clase base. | ?Puede la clase hija reemplazar a la clase padre sin causar errores? |
| ISP | `Services/IGeneralService.cs` | Interfaz demasiado grande con metodos no usados. | ?La clase esta obligada a implementar metodos que no necesita? |
| DIP | `Services/OrderService.cs` | Dependencia directa de clases concretas. | ?La logica de negocio depende de abstracciones o de implementaciones concretas? |

## Actividad sugerida para estudiantes
1. Ejecutar el proyecto.
2. Identificar las violaciones SOLID.
3. Marcar con capturas de pantalla o fragmentos de codigo los errores encontrados.
4. Proponer una refactorizacion por cada principio.
5. Corregir primero SRP y OCP.
6. Validar que el proyecto siga compilando.
7. Documentar los cambios realizados.

## Entregable sugerido
- Proyecto comprimido en ZIP.
- Informe PDF.
- Capturas del antes y despues.
- Explicacion de cada principio SOLID corregido.
- Link del repositorio GitHub.

## Advertencia docente
Este proyecto contiene errores de diseno intencionales, no errores de sintaxis. La aplicacion debe ejecutar correctamente, pero el diseno debe ser mejorado durante la practica.

## Guia rapida para el docente
1. Ejecutar el sistema.
2. Mostrar que la aplicacion carga y presenta la tabla de pedidos.
3. Abrir `Services/OrderService.cs`.
4. Preguntar que responsabilidades concentra esa clase.
5. Relacionar cada problema con SRP, OCP, LSP, ISP y DIP.
6. Pedir que corrijan primero por fases y no todo a la vez.

