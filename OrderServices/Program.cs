using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using EventBus;
using EventBus.Events;
using OrderServices.Commands;
using OrderServices.Infrastructure;
using OrderServices.Queries;
using OrderServices.Sagas;
using SharedKernel.Abstractions;
using SharedKernel.Events;
using SharedKernel.Orders;
using SharedKernel.Orders.Events;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCqrsAndInMemoryEventBus();
builder.Services.AddSingleton<IOrderStore, InMemoryOrderStore>();
builder.Services.AddScoped<ICommandHandler<CreateOrderCommand, OrderDto>, CreateOrderCommandHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderDto?>, GetOrderByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrdersQuery, IReadOnlyCollection<OrderDto>>, GetOrdersQueryHandler>();
builder.Services.AddScoped<OrderSaga>();
builder.Services.AddScoped<IIntegrationEventHandler<OrderStartedIntegrationEvent>>(provider => provider.GetRequiredService<OrderSaga>());
builder.Services.AddScoped<IIntegrationEventHandler<InventoryReservedIntegrationEvent>>(provider => provider.GetRequiredService<OrderSaga>());
builder.Services.AddScoped<IIntegrationEventHandler<InventoryReservationFailedIntegrationEvent>>(provider => provider.GetRequiredService<OrderSaga>());
builder.Services.AddScoped<IIntegrationEventHandler<PaymentCompletedIntegrationEvent>>(provider => provider.GetRequiredService<OrderSaga>());
builder.Services.AddScoped<IIntegrationEventHandler<PaymentFailedIntegrationEvent>>(provider => provider.GetRequiredService<OrderSaga>());

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!))
            };
    });

builder.Services.AddAuthorization();
var app = builder.Build();

var eventBus = app.Services.GetRequiredService<IEventBus>();
eventBus.Subscribe<OrderStartedIntegrationEvent, OrderSaga>();
eventBus.Subscribe<InventoryReservedIntegrationEvent, OrderSaga>();
eventBus.Subscribe<InventoryReservationFailedIntegrationEvent, OrderSaga>();
eventBus.Subscribe<PaymentCompletedIntegrationEvent, OrderSaga>();
eventBus.Subscribe<PaymentFailedIntegrationEvent, OrderSaga>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
