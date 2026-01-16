var builder = WebApplication.CreateBuilder(args);

// register the services
builder.Services.AddControllersWithViews();

var app = builder.Build();
//app.Run((context)=>context.Response.WriteAsJsonAsync("Response from middleware"));

//app.MapGet("/", () => "Hello World!");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );

app.Run();
