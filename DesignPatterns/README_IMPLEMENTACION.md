# Implementación sugerida para el taller UDLA

Esta versión aplica los siguientes patrones y buenas prácticas:

- Repository Pattern con `IVehicleRepository`, `MyVehiclesRepository` y futuro `DBVehicleRepository`.
- Singleton con `MemoryCollection` para persistencia temporal en memoria.
- Builder con `CarBuilder` para centralizar valores por defecto, año actual y 20 propiedades futuras.
- Factory Method con `CarFactory` y factories concretas para Mustang, Explorer y Escape.
- Dependency Injection para desacoplar controlador, repositorio y factories.

Nota: esta implementación fue revisada estáticamente. No se compiló en este entorno porque no está disponible el comando `dotnet`.
