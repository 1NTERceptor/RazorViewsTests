using RazorClassLibrary;
using RazorClassLibrary.Models;
using System.Diagnostics;

var builder = Host.CreateApplicationBuilder(args);

var listener = new DiagnosticListener("Microsoft.AspNetCore");
builder.Services.AddSingleton<DiagnosticSource>(listener);
builder.Services.AddSingleton<DiagnosticListener>(listener);

// 1. To rejestruje DiagnosticSource, mechanizmy logowania i inne fundamenty
builder.Services.AddLogging();
builder.Services.AddOptions();

// 2. To dodaje infrastrukturę MVC, w tym brakujący RazorPageActivator 
// i jego zależności (jak DiagnosticSource)
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// 3. Rejestracja Twojego serwisu
builder.Services.AddScoped<EmailService>();

using IHost host = builder.Build();

await TestRazorEmail(host.Services);

await host.RunAsync();

async Task TestRazorEmail(IServiceProvider services)
{
    using var scope = services.CreateScope();    

    Console.WriteLine("Hello, World!");

    var emailService = scope.ServiceProvider.GetRequiredService<EmailService>();
    var viewName = "EmailHtml";
    var model = new EmailMonit
    {
        topic = "Test Topic",
        content = "This is a test email content.",
        persons = "John Doe, Jane Smith"
    };

    var email = await emailService.GenerateEmail<EmailMonit>(viewName, model);

    Console.WriteLine(email);
}