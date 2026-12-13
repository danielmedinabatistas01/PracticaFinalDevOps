
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    var greeting = HolaMundoDocker.GreetingService.GetGreeting();

    const string html = """
        <!DOCTYPE html>
        <html lang="es">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>Hola Mundo - DevOps</title>
            <style>
                body {
                    font-family: Arial, sans-serif;
                    background: #f1f5f9;
                    display: flex;
                    justify-content: center;
                    align-items: center;
                    min-height: 100vh;
                    margin: 0;
                }

                .container {
                    background: white;
                    padding: 45px;
                    border-radius: 16px;
                    text-align: center;
                    box-shadow: 0 10px 30px rgba(0,0,0,0.1);
                }

                h1 {
                    color: #2563eb;
                }
            </style>
        </head>
        <body>
            <div class="container">
                <h1>__GREETING__</h1>
                <p>Aplicación desplegada mediante CI/CD con GitHub Actions.</p>
                <p>ASP.NET Core + Docker + Render</p>
            </div>
        </body>
        </html>
        """;

    return Results.Content(
        html.Replace("__GREETING__", greeting),
        "text/html"
    );
});

app.Run();
