namespace CSharpDeveloperTest.Task_2.Tests;

using Implementation;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

// Отключаем параллельный запуск тестов, работающих с общим статическим состоянием.
[CollectionDefinition("CounterServer", DisableParallelization = true)]
public class CounterServerCollection
{
}

[Collection("CounterServer")]
public class CounterServerTests
{
    [Fact]
    public void AddToCount_PositiveValue_IncreasesCount()
    {
        var initial = CounterServer.GetCount();

        CounterServer.AddToCount(5);

        Assert.Equal(initial + 5, CounterServer.GetCount());
    }

    [Fact]
    public void AddToCount_NegativeValue_DecreasesCount()
    {
        var initial = CounterServer.GetCount();

        CounterServer.AddToCount(-3);

        Assert.Equal(initial - 3, CounterServer.GetCount());
    }

    [Fact]
    public void AddToCount_ZeroValue_DoesNotChangeCount()
    {
        var initial = CounterServer.GetCount();

        CounterServer.AddToCount(0);

        Assert.Equal(initial, CounterServer.GetCount());
    }

    [Fact]
    public async Task AddToCount_ConcurrentWriters_NoLostUpdates()
    {
        var initial = CounterServer.GetCount();

        const int writerCount = 8;
        const int addsPerWriter = 10_000;

        using var start = new ManualResetEventSlim(false);

        var writerTasks = Enumerable.Range(0, writerCount)
            .Select(_ => Task.Run(() =>
            {
                start.Wait();

                for (var i = 0; i < addsPerWriter; i++)
                {
                    CounterServer.AddToCount(1);
                }
            }))
            .ToArray();

        start.Set();

        await Task.WhenAll(writerTasks);

        Assert.Equal(initial + writerCount * addsPerWriter, CounterServer.GetCount());
    }

    [Fact]
    public async Task MixedReadersAndWriters_WorkWithoutDeadlock_AndFinalCountIsCorrect()
    {
        var initial = CounterServer.GetCount();

        const int writerCount = 4;
        const int readerCount = 8;
        const int addsPerWriter = 5_000;

        var expectedFinal = initial + writerCount * addsPerWriter;

        // Синхронизация потоков
        using var start = new ManualResetEventSlim(false);
        using var cts = new CancellationTokenSource();

        var writerTasks = Enumerable.Range(0, writerCount)
            .Select(_ => Task.Run(() =>
            {
                start.Wait();

                for (var i = 0; i < addsPerWriter; i++)
                {
                    CounterServer.AddToCount(1);
                }
            }))
            .ToArray();

        var readerTasks = Enumerable.Range(0, readerCount)
            .Select(_ => Task.Run(() =>
            {
                start.Wait();

                while (!cts.Token.IsCancellationRequested)
                {
                    var current = CounterServer.GetCount();

                    // Во время теста только добавляем положительные значения,
                    // поэтому текущее значение должно оставаться в ожидаемом диапазоне.
                    Assert.InRange(current, initial, expectedFinal);
                }
            }))
            .ToArray();

        start.Set();

        await Task.WhenAll(writerTasks);

        cts.Cancel();

        await Task.WhenAll(readerTasks);

        Assert.Equal(expectedFinal, CounterServer.GetCount());
    }
}
