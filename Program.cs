
using StatusEngineApi.Domain.Entities;
using StatusEngineApi.Application.StatusEngine;
using StatusEngineApi.Application.Rules;
using StatusEngineApi.Application.UseCases.Notification;
using StatusEngineApi.Infrastructure;
using StatusEngineApi.Domain.Repositories;
using StatusEngineApi.Application.Composition;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Engine
builder.Services.AddScoped<
    IStatusEngine<Notification, NotificationTransition>,
    StatusEngine<Notification, NotificationTransition>
>();

builder.Services.AddScoped<
    IStatusEngine<NotificationComposition, NotificationTransition>,
    StatusEngine<NotificationComposition, NotificationTransition>
>();

// Rules
builder.Services.AddScoped<
    ITransitionRule<Notification, NotificationTransition>,
    CriarNotificationRule
>();
builder.Services.AddScoped<
    ITransitionRule<NotificationComposition, NotificationTransition>,
    ValidarNotificationCompositionRule

>();


// Repo
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IClaimRepository, ClaimRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();

builder.Services.AddScoped<CreateNotificationHandler>();
builder.Services.AddScoped<CreateNotificationWithHandlerHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
