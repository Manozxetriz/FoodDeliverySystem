using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GlobalEntityLayer.Interfaces;
using GlobalEntityLayer.ViewModels.OrderViewModel;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.SignalR;

namespace BusinessLayer.Services
{
    public class OrderProcessingBgService : BackgroundService
    {
        private readonly IRabbitMqService _rabbitMqService;
        private readonly ILogger<OrderProcessingBgService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
     

        public OrderProcessingBgService(
            IRabbitMqService rabbitMqService,
            ILogger<OrderProcessingBgService> logger,
            IServiceScopeFactory scopeFactory)
        {
            _rabbitMqService = rabbitMqService;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            ConsumeNewOrders(stoppingToken);
            ConsumeReadyForDeliveryOrders();

            return Task.CompletedTask;
        }

        private void ConsumeNewOrders(CancellationToken stoppingToken)
        {
            _rabbitMqService.Consume("new-orders", async rawMsg =>
            {
                try
                {
                    var message = JsonSerializer.Deserialize<OrderMessage>(rawMsg);
                    if (message == null)
                        return;

                    _logger.LogInformation($"🕒 Received new order {message.OrderId}, simulating processing delay...");

                    await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);

                    bool accepted = new Random().Next(100) < 80;

                    using var scope = _scopeFactory.CreateScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

                    if (accepted)
                    {
                        await orderService.MarkAsAccepted(message.OrderId);
                        message.Action = "Accepted";
                        _rabbitMqService.Publish("ready-for-delivery", message);
                        _logger.LogInformation($"✅ Order {message.OrderId} accepted and forwarded to ready-for-delivery.");
                    }
                    else
                    {
                        await orderService.MarkAsRejected(message.OrderId);
                        message.Action = "Rejected";
                        _rabbitMqService.Publish("needs-reassignment", message);
                        _logger.LogInformation($"❌ Order {message.OrderId} rejected and needs reassignment.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "🚨 Error processing 'new-orders' queue");
                }
            });
        }

        private void ConsumeReadyForDeliveryOrders()
        {
            _rabbitMqService.Consume("ready-for-delivery", async rawMsg =>
            {
                try
                {
                    var message = JsonSerializer.Deserialize<OrderMessage>(rawMsg);
                    if (message == null)
                        return;

                    using var scope = _scopeFactory.CreateScope();
                    var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
                    var driverService = scope.ServiceProvider.GetRequiredService<IDriverService>();

                    var driver = await driverService.GetAvailableDriverAsync();
                    if (driver == null)
                    {
                        _logger.LogWarning($"🚫 No available driver for order {message.OrderId}");
                        return;
                    }

                    var assigned = await orderService.AssignDriverAsync(message.OrderId, driver.ApplicationUserId);
                    if (!assigned)
                    {
                        _logger.LogWarning($"❗Failed to assign driver to order {message.OrderId}");
                        return;
                    }

                    var statusUpdated = await orderService.UpdateOrderStatus(message.OrderId, "OutForDelivery");
                    if (statusUpdated)
                    {
                        _logger.LogInformation($"🚗 Order {message.OrderId} assigned to driver {driver.FullName} and marked as OutForDelivery.");
                    }
                    else
                    {
                        _logger.LogWarning($"❗Driver assigned but failed to update status for order {message.OrderId}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "🚨 Error processing 'ready-for-delivery' queue");
                }
            });
        }
    }
}
