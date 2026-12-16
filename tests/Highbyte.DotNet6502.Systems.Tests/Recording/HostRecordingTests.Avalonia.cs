using Highbyte.DotNet6502.Impl.Avalonia.Monitor;
using Highbyte.DotNet6502.Monitor;

namespace Highbyte.DotNet6502.Systems.Tests.Recording;

public partial class HostRecordingTests
{
    [Fact]
    public async Task Avalonia_monitor_rejects_commands_during_recording()
    {
        var (host, _) = await BuildHostAsync();
        await host.Start();
        using var output = new MemoryStream();
        await host.StartDemoRecordingAsync(output);

        var monitor = new AvaloniaMonitor(host.CurrentSystemRunner!, new MonitorConfig());
        Assert.Throws<InvalidOperationException>(() => monitor.Enable());
        Assert.Throws<InvalidOperationException>(() => monitor.ProcessCommand("r a $42"));
        host.Close();
    }
}
