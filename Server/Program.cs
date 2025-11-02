using GoGameGrpc;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// garante HTTP/2 para gRPC
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5050, o => o.Protocols = HttpProtocols.Http2);
});

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<GoGameService>();
app.MapGet("/", () => "Servidor GO ativo na porta 5050");

Console.WriteLine("Servidor GO inicializando na porta 5050...");
app.Run();
