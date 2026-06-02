# SRP

## Problema
`Services/OrderService.cs` concentra validacion, calculo, pago, notificacion, logging y actualizacion de estados. Eso hace que tenga muchas razones para cambiar.

## Donde mirar
Revisar `Services/OrderService.cs`.

## Sintoma
Una sola clase crece demasiado y mezcla reglas de negocio con tareas tecnicas y de infraestructura.

## Cambio conceptual
Separar responsabilidades por rol: validacion, pagos, notificaciones, persistencia y registro deberian vivir en componentes distintos.

## Nota
No copiar una solucion final completa; solo usar esta pista para guiar la refactorizacion en clase.

