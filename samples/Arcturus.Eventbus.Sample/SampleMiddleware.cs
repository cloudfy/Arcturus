using Arcturus.EventBus.Middleware;
using System;
using System.Threading.Tasks;

namespace Arcturus.EventBus.Sample;

public class SampleMiddleware(EventRequestDelegate next)
{
    private readonly EventRequestDelegate _next = next;

    public async Task InvokeAsync(EventContext context)
    {
        Console.WriteLine($"SampleMiddleware: Processing event {context.EventName}...");
    }
}
