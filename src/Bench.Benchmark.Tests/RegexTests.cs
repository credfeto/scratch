using System.Threading.Tasks;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using FunFair.Test.Common;
using Xunit;

namespace Bench.Benchmark.Tests;

public sealed class RegexTests : LoggingTestBase
{
    public RegexTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public async Task Run_BenchmarksAsync()
    {
        (Summary _, AccumulationLogger logger) = await BenchmarkAsync<Benchmarks.RegexBench>(this.CancellationToken());

        this.Output.WriteLine(logger.GetLog());
    }
}
