using System.CommandLine;
using System.Globalization;
using Highbyte.DotNet6502.Utils;

namespace Highbyte.DotNet6502.Monitor.Commands;

/// <summary>
/// </summary>
public static class RegisterCommands
{
    public static Command ConfigureRegisters(this Command rootCommand, MonitorBase monitor, MonitorVariables monitorVariables)
    {
        rootCommand.Add(BuildRegistersCommand(monitor, monitorVariables));
        return rootCommand;
    }

    private static Command BuildRegistersCommand(MonitorBase monitor, MonitorVariables monitorVariables)
    {

        // r a
        var regAArg = new Argument<string>("value")
        {
            Description = "Value of A register (hex).",
            Arity = ArgumentArity.ExactlyOne
        }
        .MustBe8BitHex();

        var setRegACommand = new Command("a", "Sets A register.")
        {
            regAArg
        };
        setRegACommand.SetAction(result =>
        {
            var reg = result.GetValue(regAArg)!;
            monitor.Cpu.A = byte.Parse(reg, NumberStyles.AllowHexSpecifier, null);
            monitor.WriteOutput($"{OutputGen.GetRegisters(monitor.Cpu)}");
        });


        // r x
        var regXArg = new Argument<string>("value")
        {
            Description = "Value of X register (hex).",
            Arity = ArgumentArity.ExactlyOne
        }
        .MustBe8BitHex();

        var setRegXCommand = new Command("x", "Sets X register.")
        {
            regXArg
        };
        setRegXCommand.SetAction(result =>
        {
            var reg = result.GetValue(regXArg)!;
            monitor.Cpu.X = byte.Parse(reg, NumberStyles.AllowHexSpecifier, null);
            monitor.WriteOutput($"{OutputGen.GetRegisters(monitor.Cpu)}");
        });

        // r y
        var regYArg = new Argument<string>("value")
        {
            Description = "Value of Y register (hex).",
            Arity = ArgumentArity.ExactlyOne
        }
        .MustBe8BitHex();

        var setRegYCommand = new Command("y", "Sets Y register.")
        {
            regYArg
        };
        setRegYCommand.SetAction(result =>
        {
            var reg = result.GetValue(regYArg)!;
            monitor.Cpu.Y = byte.Parse(reg, NumberStyles.AllowHexSpecifier, null);
            monitor.WriteOutput($"{OutputGen.GetRegisters(monitor.Cpu)}");
        });

        // r sp
        var regSPArg = new Argument<string>("value")
        {
            Description = "Value of SP register (hex).",
            Arity = ArgumentArity.ExactlyOne
        }
        .MustBe8BitHex();

        var setRegSPCommand = new Command("sp", "Sets SP register.")
        {
            regSPArg
        };
        setRegSPCommand.SetAction(result =>
        {
            var reg = result.GetValue(regSPArg)!;
            monitor.Cpu.SP = byte.Parse(reg, NumberStyles.AllowHexSpecifier, null);
            monitor.WriteOutput($"{OutputGen.GetPCandSP(monitor.Cpu)}");
        });

        // r ps
        var regPSArg = new Argument<string>("value")
        {
            Description = "Value of PS register (hex).",
            Arity = ArgumentArity.ExactlyOne
        }
        .MustBe8BitHex();

        var setRegPSCommand = new Command("ps", "Sets PS register.")
        {
            regPSArg
        };
        setRegPSCommand.SetAction(result =>
        {
            var reg = result.GetValue(regPSArg)!;
            monitor.Cpu.ProcessorStatus.Value = byte.Parse(reg, NumberStyles.AllowHexSpecifier, null);
            monitor.WriteOutput($"{OutputGen.GetStatus(monitor.Cpu)}");
        });

        // r pc
        var regPCArg = new Argument<string>("value")
        {
            Description = "Value of PC register (hex).",
            Arity = ArgumentArity.ExactlyOne
        }
        .MustBe16BitHex();

        var setRegPCCommand = new Command("pc", "Sets PC register.")
        {
            regPCArg
        };
        setRegPCCommand.SetAction(result =>
        {
            var reg = result.GetValue(regPCArg)!;
            monitor.Cpu.PC = ushort.Parse(reg, NumberStyles.AllowHexSpecifier, null);
            monitor.WriteOutput($"{OutputGen.GetPCandSP(monitor.Cpu)}");
        });

        // r
        var command = new Command("r", "Show processor status and registers. CY = #cycles executed. A system's own values (a C64's VIC-II position) follow on a second line.")
        {
            setRegACommand,
            setRegXCommand,
            setRegYCommand,
            setRegSPCommand,
            setRegPSCommand,
            setRegPCCommand
        };
        command.Aliases.Add("reg");
        command.SetAction(_ =>
        {
            monitor.WriteOutput(OutputGen.GetProcessorState(monitor.Cpu, includeCycles: true));
            var systemValues = monitor.GetSystemDebugValuesLine();
            if (systemValues != null)
                monitor.WriteOutput(systemValues);
        });

        return command;
    }
}
