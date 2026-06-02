# LSP

## Problema
`Payments/PaymentMethod.cs` tiene una clase hija que rompe el comportamiento esperado al lanzar una excepcion en tiempo de ejecucion.

## Donde mirar
Revisar `Payments/PaymentMethod.cs` y `Payments/DisabledPaymentMethod.cs`.

## Sintoma
No todas las subclases se pueden usar donde se espera la clase base, porque una de ellas no cumple el mismo contrato de comportamiento.

## Cambio conceptual
Revisar si la jerarquia representa sustitucion real o si necesita otro diseno mas adecuado para el dominio.

## Nota
La idea es identificar el problema, no reemplazar todavia la implementacion completa.

