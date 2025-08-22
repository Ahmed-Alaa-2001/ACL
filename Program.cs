using Microsoft.EntityFrameworkCore;
using ACL.Data;
using ACL.Repositories.Interfaces;
using ACL.Repositories;
using ACL.Services.Interfaces;
using ACL.Services;
using ACL.Configuration;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

    builder.Services.AddDbContext<ACLDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

    builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
    builder.Services.AddScoped<IPermissionGroupRepository, PermissionGroupRepository>();
    builder.Services.AddScoped<IUserGroupRepository, UserGroupRepository>();
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<IUserPermissionIndexRepository, UserPermissionIndexRepository>();
    builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();


    builder.Services.AddScoped<IPermissionService, PermissionService>();
    builder.Services.AddScoped<IPermissionGroupService, PermissionGroupService>();
    builder.Services.AddScoped<IUserGroupService, UserGroupService>();
    builder.Services.AddScoped<IUserService, UserService>();

    builder.Services.AddScoped<IPermissionCheckService, PermissionCheckService>();

    builder.Services.AddScoped<IInvoiceService, InvoiceService>();

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "ACL API",
            Version = "v1",
            Description = "Access Control List API for managing permissions, users, and groups"
        });
    });

    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
    });

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseCors();
    app.UseAuthorization();

    app.MapControllers();

    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ACLDbContext>();
        context.Database.EnsureCreated();
        
        var userPermissionIndexRepo = scope.ServiceProvider.GetRequiredService<IUserPermissionIndexRepository>();
        await userPermissionIndexRepo.RebuildAllIndexesAsync();
}

 if (app.Environment.IsDevelopment())
    {
        var environment = app.Environment;
        var port = builder.Configuration.GetValue<string>("ASPNETCORE_HTTPS_PORT") ?? builder.Configuration.GetValue<string>("ASPNETCORE_HTTP_PORT") ?? "5001";
        var scheme = environment.IsDevelopment() ? "https" : "https";
        var hostUrl = $"{scheme}://localhost:{port}/swagger";

        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = hostUrl,
            UseShellExecute = true
        });
    }

    app.Run();
