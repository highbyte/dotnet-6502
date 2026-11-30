using System.CommandLine;

namespace Highbyte.DotNet6502.Monitor.Commands;

/// <summary>
/// </summary>
public static class OptionCommands
{
    public static Command ConfigureOptions(this Command rootCommand, MonitorBase monitor, MonitorVariables monitorVariables)
    {
        rootCommand.Add(BuildOptionsCommand(monitor, monitorVariables));
        return rootCommand;
    }

    private static Command BuildOptionsCommand(MonitorBase monitor, MonitorVariables monitorVariables)
    {

        // o u
        var uValArg = new Argument<string>("flag")
        {
            Description = "Unknown instruction flag",
            Arity = ArgumentArity.ExactlyOne
        }
        .MustBeIntegerFlag();

        var unknownInsCommand = new Command("u", "Flag how to handle unknown instructions (0 = continue, 1 = stop).")
        {
            uValArg
        };
        unknownInsCommand.SetAction(result =>
        {
            var uVal = result.GetValue(uValArg)!;
            var value = uVal;
            monitor.Options.StopAfterUnknownInstruction = value == "1";
            monitor.ApplyOptionsOnBreakPointExecEvaluator();
            monitor.ShowOptions();
        });


        // o b
        var bValArg = new Argument<string>("flag")
        {
            Description = "BRK instruction flag",
            Arity = ArgumentArity.ExactlyOne
        }
        .MustBeIntegerFlag();

        var bpCommand = new Command("b", "Flag how to handle BRK instruction (0 = continue, 1 = stop).")
        {
            bValArg
        };
        bpCommand.SetAction(result =>
        {
            var bVal = result.GetValue(bValArg)!;
            var value = bVal;
            monitor.Options.StopAfterBRKInstruction = value == "1";
            monitor.ApplyOptionsOnBreakPointExecEvaluator();
            monitor.ShowOptions();
        });


        // o
        var command = new Command("o", "Show global options.")
        {
            unknownInsCommand,
            bpCommand
        };
        command.Aliases.Add("options");
        // Default command for "o" if no subcommand is specified.
        command.SetAction(_ =>
        {
            monitor.ShowOptions();
        });

        return command;
    }
}
