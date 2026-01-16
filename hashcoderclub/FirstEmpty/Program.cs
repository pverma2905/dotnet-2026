var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Use((context, next) => {
    context.Response.WriteAsync("Text from use1 middleware");
    return next();
});
app.Use((context,next) => {
    context.Response.WriteAsync("Text from use2 middleware");
    return next();
});
app.Run((context) => context.Response.WriteAsync("Response from middleware Run"));
app.MapGet("/", () => "Hello World!");


app.Run();
