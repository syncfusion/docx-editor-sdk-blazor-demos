using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using BlazorDemos.Components;
using BlazorDemos.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Blazor.Popups;
using Syncfusion.Blazor;
using SmartComponents.LocalEmbeddings;
using Syncfusion.Blazor.SmartComponents;
using BlazorDemos.Service;
using FileManagerAI.Services;
using Microsoft.AspNetCore.Http;
using Syncfusion.Licensing;
using Syncfusion.Telemetry;
using System;
using System.Net.Http;
using Microsoft.AspNetCore.Components;
using Syncfusion.Blazor.AI;
using Microsoft.Extensions.AI;

// Disable Syncfusion telemetry data collection.
Telemetry.Disable();

var licenseKey = "";
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped(sp =>
{
    NavigationManager UriHelper = sp.GetRequiredService<NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(UriHelper.BaseUri) };
});
// Add services to the container.
builder.Services.AddRazorComponents()
.AddInteractiveServerComponents();
builder.Services.AddRazorPages();
SyncfusionLicenseProvider.RegisterLicense(licenseKey);
#region AI Integration
// Local Embeddings
builder.Services.AddSingleton<LocalEmbedder>();
// Smart Components
#region AI services
/* OpenAI Service */
/* OpenAI requests are routed through the Cloudflare AI Gateway (OpenAI-compatible /chat/completions endpoint). */
// Set these as environment variables (Azure app settings or launchSettings.json). The dummy defaults only let the other samples start; AI samples need real values.
string cloudflareBaseUrl = builder.Configuration["CLOUDFLARE_AI_BASE_URL"] is { Length: > 0 } configuredUrl
    ? configuredUrl
    : "https://gateway.ai.cloudflare.com/v1/your-account-id/your-gateway-id/openai/chat/completions";
string cloudflareApiToken = builder.Configuration["CLOUDFLARE_AI_API_TOKEN"] is { Length: > 0 } configuredToken
    ? configuredToken
    : "your-cloudflare-token";
string cloudflareModel = builder.Configuration["CLOUDFLARE_AI_MODEL"] is { Length: > 0 } configuredModel
    ? configuredModel
    : "gpt-4o-mini";
// Optional: BYOK alias configured on the gateway (e.g. openai-blazor-core-docs).
string? cloudflareByokAlias = builder.Configuration["CLOUDFLARE_AI_BYOK_ALIAS"];
if (!Uri.TryCreate(cloudflareBaseUrl, UriKind.Absolute, out Uri? cloudflareUri) || cloudflareUri.Scheme != Uri.UriSchemeHttps)
{
    throw new InvalidOperationException("CLOUDFLARE_AI_BASE_URL must be a valid HTTPS URL.");
}
if (!cloudflareUri.AbsolutePath.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException("CLOUDFLARE_AI_BASE_URL must end with '/chat/completions'.");
}
builder.Services.AddSingleton(new CloudflareAiOptions
{
    BaseUrl = cloudflareBaseUrl,
    ApiToken = cloudflareApiToken,
    Model = cloudflareModel,
    ByokAlias = cloudflareByokAlias
});
builder.Services.AddHttpClient<CloudflareChatClient>(c => c.Timeout = TimeSpan.FromSeconds(120));
builder.Services.AddScoped<IChatClient>(sp => sp.GetRequiredService<CloudflareChatClient>());
builder.Services.AddScoped<UserTokenService>();
builder.Services.AddScoped<CustomAIService>();
builder.Services.AddScoped<IChatInferenceService, CustomAIService>(sp =>
{
    UserTokenService userTokenService = sp.GetRequiredService<UserTokenService>();
    return new CustomAIService(userTokenService, sp.GetRequiredService<IChatClient>());
});

#endregion
builder.Services.AddControllers();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<SfDialogService>();
builder.Services.AddScoped<SampleService>();
builder.Services.AddSingleton<DeviceMode>();
builder.Services.AddMemoryCache();
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.Strict;
});

#region Localization
// Set the resx file folder path to access
            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
            builder.Services.AddSyncfusionBlazor();
            // Register the Syncfusion locale service to customize the  SyncfusionBlazor component locale culture
            builder.Services.AddSingleton(typeof(ISyncfusionStringLocalizer), typeof(SyncfusionLocalizer));

            var supportedCultures = new[] { "en-US", "de-DE", "fr-CH", "zh-CN" };
            var localizationOptions = new RequestLocalizationOptions()
                        .SetDefaultCulture("en-US")
                        .AddSupportedCultures(supportedCultures)
                        .AddSupportedUICultures(supportedCultures);
    #endregion
        builder.Services.AddServerSideBlazor().AddCircuitOptions(option => { option.DetailedErrors = true; });
        builder.Services.AddSignalR(o => { o.MaximumReceiveMessageSize = 102400000; });

    // Set HSTS value is 1 year. see https://aka.ms/aspnetcore-hsts.
    builder.Services.AddHsts(options =>
    {
        options.IncludeSubDomains = true;
        options.MaxAge = TimeSpan.FromDays(730);
    });

        var app = builder.Build();
    #region Localization
        app.UseRequestLocalization(localizationOptions);
    #endregion

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }
    app.UseStatusCodePagesWithRedirects("/Error");
    app.UseHttpsRedirection();
    app.UseCookiePolicy(
    new CookiePolicyOptions
    {
        Secure = CookieSecurePolicy.Always
    });
    app.UseDefaultFiles();
#if NET10_0_OR_GREATER
    app.MapStaticAssets();
#else
    app.UseStaticFiles();
#endif
    app.UseRouting();
    app.UseAntiforgery();
    app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(typeof(BlazorDemos.Pages.Index).Assembly)
    .AddInteractiveServerRenderMode();
app.MapControllers();
app.Run();
#endregion