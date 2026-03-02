using BenchmarkDotNet.Running;

// Запуск: dotnet run -c Release
// С фильтром: dotnet run -c Release -- --filter *Pack*
// Краткий прогон: dotnet run -c Release -- --job short

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

// Для быстрой отладки без BenchmarkDotNet раскомментируй:
// SP.Benchmarks.DebugRun.Run();
