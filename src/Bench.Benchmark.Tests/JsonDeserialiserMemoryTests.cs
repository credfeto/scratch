using System.Threading.Tasks;
using Bench.Benchmark.Tests.Benchmarks;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using FunFair.Test.Common;
using Xunit;

namespace Bench.Benchmark.Tests;

public sealed class JsonDeserialiserMemoryTests : LoggingTestBase
{
    public JsonDeserialiserMemoryTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public async Task Run_BenchmarksAsync()
    {
        (Summary _, AccumulationLogger logger) = await BenchmarkAsync<JsonDeserialiserMemoryBench>(
            this.CancellationToken()
        );

        this.Output.WriteLine(logger.GetLog());
    }
}
