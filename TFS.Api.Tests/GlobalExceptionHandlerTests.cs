using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using TFS.Api.Exceptions;
using TFS.Api.Middleware;

namespace TFS.Api.Tests;

public class GlobalExceptionHandlerTests
{
    private readonly Mock<ILogger<GlobalExceptionHandler>> _loggerMock;

    public GlobalExceptionHandlerTests()
    {
        _loggerMock = new Mock<ILogger<GlobalExceptionHandler>>();
    }

    private (GlobalExceptionHandler handler, DefaultHttpContext context) CreateHandler(RequestDelegate next)
    {
        var handler = new GlobalExceptionHandler(next, _loggerMock.Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return (handler, context);
    }

    private static async Task<JsonElement> ReadResponseBodyAsync(HttpResponse response)
    {
        response.Body.Seek(0, SeekOrigin.Begin);
        return await JsonSerializer.DeserializeAsync<JsonElement>(response.Body);
    }

    [Fact]
    public async Task Returns404_ForNoteNotFoundException()
    {
        var (handler, context) = CreateHandler(_ => throw new NoteNotFoundException(42));

        await handler.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.NotFound, context.Response.StatusCode);
        var body = await ReadResponseBodyAsync(context.Response);
        Assert.Contains("42", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Returns401_ForUnauthorizedAccessException()
    {
        var (handler, context) = CreateHandler(_ => throw new UnauthorizedAccessException());

        await handler.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.Unauthorized, context.Response.StatusCode);
        var body = await ReadResponseBodyAsync(context.Response);
        Assert.Equal("Unauthorized.", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Returns500_ForNoteRepositoryException()
    {
        var (handler, context) = CreateHandler(_ =>
            throw new NoteRepositoryException("DB failed", new Exception("inner")));

        await handler.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.InternalServerError, context.Response.StatusCode);
        var body = await ReadResponseBodyAsync(context.Response);
        Assert.Equal("An internal error occurred. Please try again later.", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Returns500_ForUnhandledException()
    {
        var (handler, context) = CreateHandler(_ => throw new InvalidOperationException("boom"));

        await handler.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.InternalServerError, context.Response.StatusCode);
        var body = await ReadResponseBodyAsync(context.Response);
        Assert.Equal("An unexpected error occurred. Please try again later.", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Returns503_ForHttpRequestException()
    {
        var (handler, context) = CreateHandler(_ => throw new HttpRequestException("Connection refused"));

        await handler.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.ServiceUnavailable, context.Response.StatusCode);
        var body = await ReadResponseBodyAsync(context.Response);
        Assert.Equal("An external service is currently unavailable. Please try again later.", body.GetProperty("message").GetString());
    }

    [Fact]
    public async Task DoesNotInterfere_WhenNoException()
    {
        var (handler, context) = CreateHandler(_ => Task.CompletedTask);

        await handler.InvokeAsync(context);

        Assert.Equal(200, context.Response.StatusCode);
    }

    [Fact]
    public async Task DoesNotLeakInternalDetails_ForRepositoryException()
    {
        var (handler, context) = CreateHandler(_ =>
            throw new NoteRepositoryException("SQL timeout on dbo.Notes", new Exception("connection refused")));

        await handler.InvokeAsync(context);

        var body = await ReadResponseBodyAsync(context.Response);
        var message = body.GetProperty("message").GetString();
        Assert.DoesNotContain("SQL", message);
        Assert.DoesNotContain("connection", message);
        Assert.DoesNotContain("dbo", message);
    }
}
