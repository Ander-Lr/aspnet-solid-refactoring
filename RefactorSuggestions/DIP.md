# DIP

## Problema
`Services/OrderService.cs` crea dependencias concretas con `new` en lugar de depender de abstracciones.

## Donde mirar
Revisar `Services/OrderService.cs`.

## Sintoma
La logica de negocio queda acoplada a implementaciones especificas, lo que dificulta probar y reemplazar componentes.

## Cambio conceptual
Hacer que la clase dependa de contratos y dejar la creacion de objetos concretos fuera de la logica principal.

## Nota
No resolver todo de una sola vez; usar esta guia para detectar el acoplamiento incorrecto.

