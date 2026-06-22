# MiniERP — Gestió de Productes

Mòdul de gestió de productes tipus ERP, desenvolupat amb **ASP.NET Core MVC (.NET 8)** i **C#**.

## Tecnologies
- **C# / .NET 8** (ASP.NET Core MVC)
- **Entity Framework Core** com a ORM (SQLite en local; el mateix codi funciona amb **SQL Server** canviant només `UseSqlite` per `UseSqlServer` a `Program.cs`)
- **Frontend**: HTML5, CSS3, Bootstrap i JavaScript (validació de formularis)
- Patró **Model-Vista-Controlador (MVC)**

## Funcionalitats
- CRUD complet de productes (crear, llistar, editar, veure detall i esborrar)
- Cerca per nom
- Validació de dades amb Data Annotations (servidor + client)
- Indicador visual d'estoc baix (≤ 10 unitats)
- Dades d'exemple precarregades

## Com executar
```bash
dotnet run
```
Després obre el navegador a la URL que indica la consola (p. ex. `http://localhost:5127`).
La base de dades SQLite es crea automàticament en arrencar.

## Estructura
- `Models/Producte.cs` — entitat amb validacions
- `Data/AppDbContext.cs` — context d'EF Core i dades inicials
- `Controllers/ProductesController.cs` — lògica CRUD
- `Views/Productes/` — vistes Razor
