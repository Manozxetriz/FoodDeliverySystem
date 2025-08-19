using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalEntityLayer.Interfaces
{
    public interface IRabbitMqService : IDisposable
    {
        void Publish(string queue, object message);
        void Consume(string queue, Action<string> handle);
    }
}
