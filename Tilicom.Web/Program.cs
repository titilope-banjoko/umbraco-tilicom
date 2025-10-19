using Tilicom.Persistence;
using Tilicom.Persistence.Services.Search;
using Tilicom.Presentation;
using Tilicom.Presentation.ContentFinders;
using Tilicom.Presentation.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddDeliveryApi()
    .AddSearch()
    .AddPersistence()
    .AddComposers()
    .AddPresentation()
    .AddConfiguration()
    .SetContentLastChanceFinder<PageNotFoundContentFinder>()
    .Build();

WebApplication app = builder.Build();

var env = builder.Environment;

if (env.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error/error500/");
}

await app.BootUmbracoAsync();

app
    //.UseSecurityHeaders(env) //TODO: uncomment this line after Umbraco installation.
    .UseWebMarkupMin()
    .UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseUmbracoCoreMiddleware();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseCustomEndpoints();
        u.UseInstallerEndpoints();
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();
