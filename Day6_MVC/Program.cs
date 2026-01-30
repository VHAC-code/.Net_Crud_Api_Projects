//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseRouting();

//app.UseAuthorization();

//app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=First}/{action=Index1}/{id?}")
//    .WithStaticAssets();


//app.Run();



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middleware 1: terminate when /end
app.Use(async (context, next) =>
{
    if (context.Request.Path.ToString().Contains("/end"))
    {
        await context.Response.WriteAsync("Request Ended Here");
        return;
    }
    await next();
});

// Middleware 2: write AFTER the endpoint executes to avoid changing headers after the response started
app.Use(async (context, next) =>
{
    // perform pre-next work (e.g., logging) here if needed

    await next();   // run the controller/endpoint first

    // Only write if the response hasn't been started/committed to avoid the "Headers are read-only" exception
    if (!context.Response.HasStarted)
    {
        await context.Response.WriteAsync("Hello1 Hello2 ");
    }
});

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Second}/{action=Index1}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=First}/{action=Index3}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();