using AutoMapper;
using Infrastructure.Configurations;
using Microsoft.AspNetCore.Mvc;
using Serilog;

try
{

    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();

    // builder.WebHost.ConfigureKestrel(options =>
    // {
    //     // Establece el tamaño máximo del cuerpo de la solicitud en 500 MB (en bytes)
    //     // 524288000 Bytes = 500 * 1024 * 1024
    //     options.Limits.MaxRequestBodySize = 524288000;
    // });

    builder.Services.AddControllers(options =>
    {
        // Aumenta el límite de tamaño de la data multipart/form-data.
        // 524288000 bytes = 500 MB
        options.Filters.Add(new RequestSizeLimitAttribute(524288000));
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // Sobreescribe el límite de la longitud del cuerpo multipart
        options.DisableImplicitFromServicesParameters = true;
    });

    // También debes configurar el límite máximo del cuerpo de la solicitud en la configuración del formulario
    builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
    {
        // Establece el límite del cuerpo de la solicitud multipart, por ejemplo, 500 MB.
        // El valor debe ser mayor o igual al que estableciste con [RequestSizeLimit].
        options.MultipartBodyLengthLimit = 524288000;
    });


    builder.Host.UseSerilog((ctx, lc) =>
        {
            lc.ReadFrom.Configuration(ctx.Configuration);
        });

    // --- Servicios ---
    builder.Services.AddPersistenceServices(builder.Configuration);
    builder.Services.AddApplicationServices();
    builder.Services.AddAuthenticationServices(builder.Configuration);
    builder.Services.AddInfrastructureServices(builder.Configuration);
    builder.Services.AddAuthenticationConfig();

    builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = "localhost:6379";
            options.InstanceName = "BootCamp";
        });

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        // Semilla de datos inicial
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
        var basePath = AppContext.BaseDirectory;

        if (!context.Locations.Any())
        {
            var jsonPath = Path.Combine(basePath, "Data", "countries.json");
            var importer = new CountryImporter(context);
            await importer.ImportCountriesAsync(jsonPath);
        }
    }

    app.UseCors("AllowAll");
    app.UseStaticFiles();

    app.UseHttpsRedirection();


    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación falló al iniciar");
    Console.WriteLine(ex.Message);
}
finally
{
    Log.CloseAndFlush();
}

