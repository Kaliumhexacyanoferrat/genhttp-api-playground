using BenchmarkDotNet.Running;
using GenHTTP.Bench.Benchmarks;

BenchmarkRunner.Run<FullMiddleware>();

// await new FullMiddleware().MiddlewarePass();