# ISP

## Problema
`Services/IGeneralService.cs` mezcla operaciones de varias responsabilidades en una sola interfaz grande.

## Donde mirar
Revisar `Services/IGeneralService.cs` y la clase que la implementa en `Repositories/FakeOrderRepository.cs`.

## Sintoma
Una clase queda obligada a implementar metodos que no necesita y algunos terminan vacios o con `NotImplementedException`.

## Cambio conceptual
Dividir la interfaz en contratos pequenos y enfocados para que cada clase implemente solo lo que realmente usa.

## Nota
La meta es reconocer la mala segregacion antes de disenar contratos nuevos.

