using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddDeliveryApi()
    .AddComposers()
    .Build();

var app = builder.Build();

await app.BootUmbracoAsync();

using (var scope = app.Services.CreateScope())
{
    var userGroupService = scope.ServiceProvider.GetRequiredService<IUserGroupService>();
    var adminGroup = await userGroupService.GetAsync("admin");
    const string sectionAlias = "RelationsManager.Section";
    if (adminGroup is not null && !adminGroup.AllowedSections.Contains(sectionAlias))
    {
        adminGroup.AddAllowedSection(sectionAlias);
        await userGroupService.UpdateAsync(adminGroup, Constants.Security.SuperUserKey);
    }
}

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();