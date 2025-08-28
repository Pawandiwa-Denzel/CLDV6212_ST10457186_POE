using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Files.Shares;

var builder = WebApplication.CreateBuilder(args);

// Add MVC support
builder.Services.AddControllersWithViews();

// Get connection string from appsettings.json
string conn = builder.Configuration.GetConnectionString("Storage")!;

// Register Azure clients for dependency injection
builder.Services.AddSingleton(new TableServiceClient(conn));
builder.Services.AddSingleton(new BlobServiceClient(conn));
builder.Services.AddSingleton(new QueueServiceClient(conn));
builder.Services.AddSingleton(new ShareServiceClient(conn));

var app = builder.Build();

// Auto-create resources if missing
using (var scope = app.Services.CreateScope())
{
    // Tables
    var tableSvc = scope.ServiceProvider.GetRequiredService<TableServiceClient>();
    var customersTable = tableSvc.GetTableClient("Customers");
    await customersTable.CreateIfNotExistsAsync();
    var productsTable = tableSvc.GetTableClient("Products");
    await productsTable.CreateIfNotExistsAsync();

    // Blobs
    var blobSvc = scope.ServiceProvider.GetRequiredService<BlobServiceClient>();
    var containerClient = blobSvc.GetBlobContainerClient("media");
    await containerClient.CreateIfNotExistsAsync();

    // Queues
    var queueSvc = scope.ServiceProvider.GetRequiredService<QueueServiceClient>();
    var queueClient = queueSvc.GetQueueClient("orders");
    await queueClient.CreateIfNotExistsAsync();

    // File Shares
    var shareSvc = scope.ServiceProvider.GetRequiredService<ShareServiceClient>();
    var shareClient = shareSvc.GetShareClient("contracts");
    await shareClient.CreateIfNotExistsAsync();
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Customers}/{action=Index}/{id?}");

app.Run();
