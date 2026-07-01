var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "net-launchsettings-trap (launchSettings dev portu 5111 prod'a sizmamali)");
app.Run();
