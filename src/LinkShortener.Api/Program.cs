using LinkShortener.Modules.Analytics;
using LinkShortener.Modules.ShortLinks;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

builder.Services.AddShortLinksModule().AddAnalyticsModule();

await app.RunAsync().ConfigureAwait(false);