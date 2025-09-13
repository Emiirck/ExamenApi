var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var connectionString = app.Configuration.GetConnectionString("DefaultConnection");

var endpoints = new ExamenCandelo.Logica.Endpoints(connectionString);

app.MapGet("/usuarios", async () =>
{
    var usuarios = await endpoints.ObtenerUsuariosAsync();
    return Results.Ok(usuarios);
});

app.MapGet("/usuarios/{id:int}", async (int id) =>
{
    try
    {
        var usuario = await endpoints.ObtenerUsuarioPorIdAsync(id);
        return Results.Ok(usuario);
    }
    catch (Exception ex)
    {
        return Results.NotFound(new { Message = ex.Message });
    }
});


app.MapPost("/usuarios", async (ExamenCandelo.Entidades.Usuarios usuario) =>
{
    try
    {
        var id = await endpoints.CrearUsuarioAsync(usuario);
        return Results.Created($"/usuarios/{id}", new { Id = id });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { Message = ex.Message });
    }
});

app.MapDelete("/usuarios/{id:int}", async (int id) =>
{
    try
    {
        await endpoints.EliminarUsuarioAsync(id);
        return Results.NoContent();
    }
    catch (Exception ex)
    {
        return Results.NotFound(new { Message = ex.Message });
    }
});



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
