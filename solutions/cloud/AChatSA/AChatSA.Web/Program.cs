using AChatSA.Web.Components;
using AChatSA.Web.Services;
using AChatSA.DataIngestion;
using Microsoft.Extensions.Azure;
using AChatSA.AI.Extensions;
using Azure.Identity;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var tenantId = builder.Configuration["Entra:TenantId"]
    ?? throw new InvalidOperationException("Missing configuration: Entra:TenantId. See Brian for Details.");

var credential = new AzureCliCredential(new AzureCliCredentialOptions { TenantId = tenantId });

builder.AddAChatSAAI(credential);

builder.AddAzureSearchClient("search", configureClientBuilder: c => c.WithCredential(credential));

builder.Services.AddAzureAISearchCollection<IngestedChunk>("data-achatsa-chunks");
builder.Services.AddAzureAISearchCollection<IngestedDocument>("data-achatsa-documents");
builder.Services.AddScoped<DataIngestor>();
builder.Services.AddSingleton<SemanticSearch>();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.UseStaticFiles();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// By default, we ingest PDF files from the /wwwroot/Data directory. You can ingest from
// other sources by implementing IIngestionSource.
// Important: ensure that any content you ingest is trusted, as it may be reflected back
// to users or could be a source of prompt injection risk.
// Turning off so this doesn't run up in Azure.
if (app.Environment.IsDevelopment())
{
    await DataIngestor.IngestDataAsync(
        app.Services,
        new PDFDirectorySource(Path.Combine(builder.Environment.WebRootPath, "Data")));
}

app.Run();
