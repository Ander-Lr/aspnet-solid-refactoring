# OCP

## Problema
`Services/OrderService.cs` decide el comportamiento del pago con `if` o `else if` segun `PaymentType`.

## Donde mirar
Revisar `Services/OrderService.cs`.

## Sintoma
Cada nuevo metodo de pago obliga a modificar la clase principal, en lugar de extender el sistema sin tocar lo existente.

## Cambio conceptual
Introducir una abstraccion para los pagos y delegar el comportamiento a implementaciones intercambiables.

## Nota
Usar esta guia solo como orientacion, sin escribir aun el refactor completo.

