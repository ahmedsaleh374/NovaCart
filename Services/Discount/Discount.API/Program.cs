using Common.Logging;
using Discount.API.Services;
using Discount.Application.Mappers;
using Discount.Application.Queries;
using Discount.Core.Repositories;
using Discount.Infrastructure.Extensions;
using Discount.Infrastructure.Repositories;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Host.UseSerilog(Logging.ConfigureLogging);
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(typeof(DiscountMappingProfile).Assembly);
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    Assembly.GetExecutingAssembly(),
    Assembly.GetAssembly(typeof(GetDiscountQuery))));

builder.Services.AddScoped<IDiscountRepository, DiscountRepository>();
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.MigrateDatabase<Program>();
app.UseRouting();
app.UseEndpoints(endpoints => 
{
    endpoints.MapGrpcService<DiscountService>();
    endpoints.MapGet("/",async context => 
    {
        await context.Response.WriteAsync("communication with grpc service must be made though  grpc client");
    });
});

app.Run();
#region for rest not GRPC  

//builder.Services.AddSwaggerGen(options =>
//{
//    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
//    {
//        Title = "Discount API",
//        Version = "v1",
//        Description = "This is API for Discount Microservice in Ecommerce Application",
//        Contact = new Microsoft.OpenApi.Models.OpenApiContact
//        {
//            Name = "Ahmed Saleh",
//            Email = "ahmedsaleh54007@gmail.com",
//            //Url = new Uri("")
//        }
//    });
//});

//builder.Services.AddApiVersioning(options =>
//{
//    options.ReportApiVersions = true;
//    options.AssumeDefaultVersionWhenUnspecified = true;
//    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
//});

//app.UseSwagger();
//app.UseSwaggerUI();

//app.UseAuthorization();

//app.MapControllers();


//app.MapOpenApi();
#endregion