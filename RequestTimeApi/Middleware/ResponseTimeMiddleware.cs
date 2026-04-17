using System.Diagnostics;

namespace RequestTimeApi.Middleware;

public class ResponseTimeMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ResponseTimeMiddleware> _logger;

    public ResponseTimeMiddleware(RequestDelegate next, ILogger<ResponseTimeMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. запускаем таймер
        var stopwatch = Stopwatch.StartNew();

        // 2. передаём запрос дальше
        await _next(context);

        // 3. останавливаем таймер
        stopwatch.Stop();

        var time = stopwatch.ElapsedMilliseconds;

        // 4. выводим время
        _logger.LogInformation($"Request took {time} ms");

        // 5. если долго — warning
        if (time > 500)
        {
            _logger.LogWarning($"⚠️ Slow request: {time} ms");
        }
    }
}