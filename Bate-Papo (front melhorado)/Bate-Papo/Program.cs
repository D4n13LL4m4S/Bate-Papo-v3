var builder = WebApplication.CreateBuilder(args);

// Adicione serviços
builder.Services.AddHttpClient();
builder.Services.AddRazorPages();
builder.Services.AddSignalR();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

builder.Logging.AddConsole();

builder.WebHost.UseKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 50 * 1024 * 1024;
    options.ListenAnyIP(5000);
});

var app = builder.Build();

// Configure o pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();
app.MapHub<Bate_Papo.Hubs.ChatHub>("/chatHub");

app.Run();