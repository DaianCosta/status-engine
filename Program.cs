using StatusEngine.Application.Rules;
using StatusEngine.Application.StatusEngine;
using StatusEngine.Application.UseCases.Notification;
using StatusEngine.Domain;
using StatusEngine.Infrastructure;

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

// Rules
builder.Services.AddScoped<
    ITransitionRule<Notification, NotificationTransition>,
    CriarNotificationRule
>();

// Repo
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

builder.Services.AddScoped<CreateNotificationHandler>();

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
