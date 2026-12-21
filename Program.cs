var builder = WebApplication.CreateBuilder(args);

// Render gives the port in the PORT variable
string port = Environment.GetEnvironmentVariable("PORT");
if (port != null && port != "")
{
    builder.WebHost.UseUrls("http://0.0.0.0:" + port);
}

builder.Services.AddRazorPages();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();
app.MapRazorPages();

app.Run();