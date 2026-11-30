using System.Diagnostics;
using Highbyte.DotNet6502.Systems.Instrumentation.Stats;

namespace Highbyte.DotNet6502.Systems.Tests.Instrumentation;

public class ElapsedMillisecondsTimedStatTest
{
    [Fact]
    public void Returns_ExecutionTime_In_GetStatMilliseconds()
    {
        // Arrange
        var stat = new ElapsedMillisecondsTimedStat(samples: 1);

        var outer = Stopwatch.StartNew();
        stat.Start();
        var inner = Stopwatch.StartNew();
        Thread.Sleep(2);
        inner.Stop();
        stat.Stop();
        outer.Stop();

        Assert.InRange(stat.GetStatMilliseconds()!.Value, inner.Elapsed.TotalMilliseconds, outer.Elapsed.TotalMilliseconds);
    }

    [Fact]
    public void When_Used_With_Cont_Returns_ExecutionTime_In_GetStatMilliseconds()
    {
        // Arrange
        var stat = new ElapsedMillisecondsTimedStat(samples: 1);

        // Bracket both measured intervals. Scheduler delays can extend any Sleep.
        var outer = new Stopwatch();
        var inner = new Stopwatch();
        foreach (var delay in new[] { 2, 3 })
        {
            outer.Start();
            stat.Start(cont: true);
            inner.Start();
            Thread.Sleep(delay);
            inner.Stop();
            stat.Stop(cont: true);
            outer.Stop();
        }
        stat.Stop();

        Assert.InRange(stat.GetStatMilliseconds()!.Value, inner.Elapsed.TotalMilliseconds, outer.Elapsed.TotalMilliseconds);
    }

    [Fact]
    public void GetDescription_WhenUsed_Returns_Null_When_No_Data_Yet()
    {
        // Arrange
        var stat = new ElapsedMillisecondsTimedStat(samples: 1);

        // Act
        // Assert
        Assert.Equal("null", stat.GetDescription());
    }

    [Fact]
    public void GetDescription_WhenUsed_Returns_Special_String_When_Duration_Is_Less_Than_OneHundreds_Of_A_Millisecond()
    {
        // Arrange
        var stat = new ElapsedMillisecondsTimedStat(samples: 1);

        // Act
        stat.SetFakeMSValue(0.0099);

        // Assert
        Assert.Equal("< 0.01ms", stat.GetDescription());
    }

    [Fact]
    public void GetDescription_WhenUsed_Returns_String_With_Milliseconds()
    {
        // Arrange
        var stat = new ElapsedMillisecondsTimedStat(samples: 1);

        // Act
        var sleepMs = 2;
        stat.Start();
        Thread.Sleep(sleepMs);
        stat.Stop();
        // Assert
        var ms = stat.GetStatMilliseconds();
        Assert.NotNull(ms);
        Assert.Equal($"{Math.Round(ms.Value, 2).ToString("0.00")}ms", stat.GetDescription());
    }
}
