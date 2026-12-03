using Application.Interfaces;
using Application.Services;
using Microsoft.AspNetCore.Rewrite;

var builder = WebApplication.CreateBuilder(args);

// Singleton Service Lifetime - TIME AND GUID DOESNT CHANGE
// builder.Services.AddSingleton<IWelcomeService, WelcomeService>();

// Scoped Service LifeTime - Refresh the browser window and note that the time changes every time and the GUID is different each time
// builder.Services.AddScoped<IWelcomeService, WelcomeService>();

// Transient Service LifeTime - the GUID in each message is different because each instance of the service is unique.
builder.Services.AddTransient<IWelcomeService, WelcomeService>();

var app = builder.Build();

app.Use(
    async (context, next) =>
    {
        await next();
        Console.WriteLine(
            $"{context.Request.Method} {context.Request.Path} {context.Response.StatusCode}"
        );
    }
);
app.UseRewriter(new RewriteOptions().AddRedirect("history", "about"));
app.MapGet("/", () => "Welcome to Contoso!");
app.MapGet("/about", () => "Contoso was founded in 2000.");
app.MapGet(
    "/welcome",
    async (IWelcomeService welcomeService1, IWelcomeService welcomeService2) =>
    {
        string message1 = $"Message1: {welcomeService1.GetWelcomeMessage()}";
        string message2 = $"Message2: {welcomeService2.GetWelcomeMessage()}";
        return $"{message1}\n{message2}";
    }
);
app.Run();
