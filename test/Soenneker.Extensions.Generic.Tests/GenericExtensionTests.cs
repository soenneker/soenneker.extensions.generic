using System;
using System.Text.Json;
using System.IO;
using System.Text;
using System.Threading;
using AwesomeAssertions;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Generic.Tests;

public class GenericExtensionTests : UnitTest
{
    [Test]
    public void ToBase64Json_matches_generated_serialization_on_repeated_calls()
    {
        var info = TestJsonContext.Get<StreamPayload>();
        foreach (int id in new[] { 1, int.MaxValue, 0 })
        {
            var value = new StreamPayload { Id = id };
            string expected = Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(value, info));
            value.ToBase64Json(info).Should().Be(expected);
        }
    }

    [Test]
    public async System.Threading.Tasks.ValueTask ToStream_replaces_existing_stream_content(CancellationToken cancellationToken)
    {
        var stream = new MemoryStream(Encoding.UTF8.GetBytes("this is stale content that must not remain"));

        System.IO.Stream result = await new StreamPayload { Id = 1 }.ToStream(stream, TestJsonContext.Get<StreamPayload>(), cancellationToken);

        result.Should().BeSameAs(stream);
        result.Position.Should().Be(0);

        using var reader = new StreamReader(result, Encoding.UTF8, leaveOpen: true);
        (await reader.ReadToEndAsync(cancellationToken: cancellationToken)).Should().Be("{\"id\":1}");
    }
}

public sealed class StreamPayload
{
    public int Id { get; set; }
}
