//using Confluent.Kafka;
//using Microsoft.EntityFrameworkCore;
//using Practitioners.Api.Models;
//using Practitioners.Api.Data;
//using System.Text.Json;
//using Practitioners.Data;

//var builder = Host.CreateApplicationBuilder(args);

//builder.Services.AddDbContext<AppDbContext>(opt =>
//    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

//builder.Services.AddHostedService<PractitionerImportConsumer>();

//var host = builder.Build();
//await host.RunAsync();