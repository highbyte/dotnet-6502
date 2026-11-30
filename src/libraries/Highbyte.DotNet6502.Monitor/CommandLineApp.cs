using System.CommandLine;
using System.CommandLine.Help;
using Highbyte.DotNet6502.Monitor.Commands;
using Highbyte.DotNet6502.Monitor.SystemSpecific;

namespace Highbyte.DotNet6502.Monitor;

/// <summary>
/// </summary>
public static class CommandLineApp
{
    public static Command Build(MonitorBase monitor, MonitorVariables monitorVariables, MonitorConfig options, InvocationConfiguration invocation)
    {

        var root = new Command(
            "DotNet6502Monitor",
            "DotNet 6502 machine code monitor for the DotNet 6502 emulator library." + Environment.NewLine +
            "By Highbyte 2024." + Environment.NewLine +
            "Source at: https://github.com/highbyte/dotnet-6502")
        {
        };

        root.ConfigureRegisters(monitor, monitorVariables);
        root.ConfigureMemory(monitor, monitorVariables);
        root.ConfigureDisassembly(monitor, monitorVariables);
        root.ConfigureExecution(monitor, monitorVariables);
        root.ConfigureBreakpoints(monitor, monitorVariables);
        root.ConfigureFiles(monitor, monitorVariables);
        root.ConfigureReset(monitor, monitorVariables);
        root.ConfigureOptions(monitor, monitorVariables);

        // Add any system-specific monitor commands if the system implements it.
        if (monitor.SystemRunner.System is ISystemMonitor systemWithMonitor)
        {
            var monitorCommands = systemWithMonitor.GetSystemMonitorCommands();
            monitorCommands.Configure(root, monitor);
        }

        var quitCmd = new Command("q", "Quit monitor");
        quitCmd.Aliases.Add("quit");
        quitCmd.Aliases.Add("exit");
        quitCmd.SetAction(_ => (int)CommandResult.Quit);
        root.Add(quitCmd);

        var helpCmd = new Command("?", "Help");
        helpCmd.SetAction(_ => root.Parse("--help").Invoke(invocation));
        root.Add(helpCmd);

        root.Add(new HelpOption
        {
            Recursive = true,
            Action = new HelpAction { MaxWidth = options.MaxLineLength ?? int.MaxValue }
        });
        return root;
    }
}
