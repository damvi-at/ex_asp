using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using App.Data;
using App.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// The name must match "ConnectionStrings" in appsettings.json, otherwise it's null and crashes on startup
builder.Services.AddDbContext<StreamingContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")).UseLazyLoadingProxies());

builder.Services.AddControllers().AddJsonOptions(options => {
    var json = options.JsonSerializerOptions;
    json.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    json.Converters.Add(new JsonStringEnumConverter());
    json.PropertyNamingPolicy = null;
    json.NumberHandling = JsonNumberHandling.Strict;
    // Lazy loading proxies don't always respect [JsonIgnore]: this strips every [JsonIgnore] property, proxies included
    json.TypeInfoResolver = new DefaultJsonTypeInfoResolver {
        Modifiers = {
            typeInfo => {
                foreach (var property in typeInfo.Properties.ToList())
                    if (property.AttributeProvider is MemberInfo member &&
                        Attribute.IsDefined(member, typeof(JsonIgnoreAttribute), true))
                        typeInfo.Properties.Remove(property);
            }
        }
    };
});

// Without Strict here, Swagger UI types ints as "integer | string" and won't send them
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

// One per service
builder.Services.AddScoped<CanalService>();
builder.Services.AddScoped<EmissioService>();

builder.Services.AddOpenApi();

var app = builder.Build();

// No EnsureCreated: the exam's .db already exists. If it's missing, you get "no such table" instead of a silent empty DB

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "App v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();