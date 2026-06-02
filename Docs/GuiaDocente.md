# Guia Docente

## Proposito
Usar SolidShopDemo como ejemplo practico para identificar malas decisiones de diseno y discutir como afectan la mantenibilidad.

## Secuencia sugerida en clase
1. Ejecutar `dotnet run` y abrir la aplicacion en el navegador.
2. Mostrar la pantalla principal con los pedidos cargados en memoria.
3. Probar los botones de pago y notificacion para verificar que el sistema funciona.
4. Abrir `Services/OrderService.cs` y leer sus responsabilidades.
5. Senalar los comentarios `PROBLEMA SOLID` y `PISTA PARA CORREGIR`.
6. Relacionar cada bloque con SRP, OCP, LSP, ISP y DIP.
7. Pedir propuestas de refactorizacion antes de escribir codigo nuevo.
8. Corregir primero SRP y OCP como practica guiada.
9. Validar que el proyecto siga compilando despues de cada cambio.

## Mensaje clave
La meta no es romper la aplicacion, sino reconocer que puede funcionar y aun asi estar mal diseñada.

