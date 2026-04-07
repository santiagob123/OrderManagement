# Arquitectura: ¿Cuándo es Sobreingeniería?

En esta Semana 4 hemos migrado a **Clean Architecture**. Es una herramienta poderosa, pero no siempre es la solución correcta.

## Clean Architecture vs. N-Capas Simple

### ❌ NO USAR Clean Architecture (Sobreingeniería) si:
1. **CRUD Simple:** Si el sistema solo guarda y lee datos sin lógica compleja, 4 proyectos y MediatR son un estorbo.
2. **Prototipos/MVPs:** La velocidad de desarrollo es prioridad. Un solo proyecto Web API con EF Core directo es más rápido.
3. **Equipos Pequeños:** Si solo una persona mantiene el código, la cantidad de "ceremonia" (crear Command, Handler, DTO para cada endpoint) reduce la productividad.

### ✅ USAR Clean Architecture si:
1. **Lógica de Negocio Compleja:** Cuando las reglas cambian frecuentemente y deben estar aisladas de la base de datos o la UI.
2. **Escalabilidad y Testing:** Si necesitas tests unitarios sólidos sin depender de la base de datos real.
3. **Independencia Tecnológica:** Si planeas cambiar de base de datos (e.g., SQLite a SQL Server) o de UI sin tocar el núcleo del negocio.

### Conclusión - Bloque de Fundamentos
Hemos pasado de un controlador "Gordo" (Semana 1) a una arquitectura desacoplada y profesional. Este es el estándar para aplicaciones empresariales modernas en .NET.
