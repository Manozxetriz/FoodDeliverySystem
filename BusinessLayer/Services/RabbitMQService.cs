using System;
using System.Text;
using System.Text.Json;
using GlobalEntityLayer.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace BusinessLayer.Services
{
    public class RabbitMQService : IRabbitMqService, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMQService()
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

         
            foreach (var queue in new[]
            {
                "new-orders",
                "ready-for-delivery",
                "needs-reassignment",
                "assign-driver",
                "complete-delivery"
            })
            {
                _channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);
            }
        }

        public void Publish(string queue, object message)
        {
            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);
            _channel.BasicPublish(exchange: "", routingKey: queue, basicProperties: null, body: body);
        }

        public void Consume(string queue, Action<string> handle)
        {
            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (model, ea) =>
            {
                var message = Encoding.UTF8.GetString(ea.Body.ToArray());
                handle(message);
                _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            };

            _channel.BasicConsume(queue: queue, autoAck: false, consumer: consumer);
        }

        public void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
        }
    }
}
