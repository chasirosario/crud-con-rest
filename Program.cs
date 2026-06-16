using Npgsql;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/estudiantes", () =>
{
    string conexion =
        "Host=localhost;Database=practicarest;Username=postgres;Password=Postgres2026!";

    using var db = new NpgsqlConnection(conexion);

    var estudiantes = db.Query(
        "SELECT id, nombre, carrera FROM estudiante");

    return estudiantes;
});
app.MapPost("/estudiantes", (Estudiante estudiante) =>
{
    string conexion =
        "Host=localhost;Database=practicarest;Username=postgres;Password=Postgres2026!";

    using var db = new NpgsqlConnection(conexion);

    db.Execute(
        @"INSERT INTO estudiante(nombre, carrera)
          VALUES(@Nombre, @Carrera)",
        estudiante);

    return Results.Ok(new
    {
        mensaje = "Estudiante agregado correctamente"
    });
});
app.MapPut("/estudiantes/{id}", (int id, Estudiante estudiante) =>
{
    string conexion =
        "Host=localhost;Database=practicarest;Username=postgres;Password=Postgres2026!";

    using var db = new NpgsqlConnection(conexion);

    db.Execute(
        @"UPDATE estudiante
          SET nombre = @Nombre,
              carrera = @Carrera
          WHERE id = @Id",
        new
        {
            Id = id,
            estudiante.Nombre,
            estudiante.Carrera
        });

    return Results.Ok(new
    {
        mensaje = "Estudiante actualizado correctamente"
    });
});
app.MapDelete("/estudiantes/{id}", (int id) =>
{
    string conexion =
        "Host=localhost;Database=practicarest;Username=postgres;Password=Postgres2026!";

    using var db = new NpgsqlConnection(conexion);

    db.Execute(
        "DELETE FROM estudiante WHERE id = @Id",
        new { Id = id });

    return Results.Ok(new
    {
        mensaje = "Estudiante eliminado correctamente"
    });
});
app.Run();