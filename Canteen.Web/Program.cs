var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/", () => "Akwaaba! This is only a course test.");
app.Run();
