using Highbyte.DotNet6502.Monitor.Tests.Helpers;
using Highbyte.DotNet6502.Systems;

namespace Highbyte.DotNet6502.Monitor.Tests;

public class MonitorCommandLineTests
{
    private readonly TestMonitor _monitor = new(new SystemRunner(new TestSystem()), new MonitorConfig());

    [Theory]
    [InlineData("?")]
    [InlineData("--help")]
    [InlineData("-?")]
    public void RootHelpGoesToTheEmbeddedMonitor(string command)
    {
        Assert.Equal(CommandResult.Ok, _monitor.SendCommand(command));
        Assert.Contains(_monitor.Output, line => line.Contains("Quit monitor"));
    }

    [Fact]
    public void SubcommandHelpDoesNotExecuteTheCommand()
    {
        Assert.Equal(CommandResult.Ok, _monitor.SendCommand("r a --help"));
        Assert.Contains(_monitor.Output, line => line.Contains("Sets A register"));
    }

    [Theory]
    [InlineData("quit", CommandResult.Quit)]
    [InlineData("exit", CommandResult.Quit)]
    [InlineData("g", CommandResult.Continue)]
    [InlineData("r a zz", CommandResult.Error)]
    [InlineData("not-a-command", CommandResult.Error)]
    public void ReportsCommandOutcome(string command, CommandResult expected)
        => Assert.Equal(expected, _monitor.SendCommand(command));
}
