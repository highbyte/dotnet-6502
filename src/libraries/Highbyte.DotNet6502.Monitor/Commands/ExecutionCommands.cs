using System.CommandLine;
using System.Globalization;
using Highbyte.DotNet6502.Systems.Debugger;
using Highbyte.DotNet6502.Utils;

namespace Highbyte.DotNet6502.Monitor.Commands;

/// <summary>
/// </summary>
public static class ExecutionCommands
{
    public static Command ConfigureExecution(this Command rootCommand, MonitorBase monitor, MonitorVariables monitorVariables)
    {
        rootCommand.Add(BuildGoCommand(monitor));
        rootCommand.Add(BuildGoUntilCommand(monitor));
        rootCommand.Add(BuildSingleStepCommand(monitor));
        return rootCommand;
    }

    private static Command BuildGoUntilCommand(MonitorBase monitor)
    {
        var conditionArg = new Argument<string[]>("condition")
        {
            Description = "Condition in breakpoint-condition syntax, e.g. A == $FF && X == 0, or RASTER == 100 on a C64.",
            Arity = ArgumentArity.OneOrMore
        };
        var command = new Command("gu", "Continue execution until a condition is true, checked before each instruction regardless of address.")
        {
            conditionArg,
        };
        command.SetAction(result =>
        {
            var conditionWords = result.GetValue(conditionArg)!;
            var condition = string.Join(' ', conditionWords);
            if (!BreakpointConditionEvaluator.TryParse(condition, monitor.Cpu, monitor.Mem, monitor.Evaluator.DebugValues, out var error))
            {
                monitor.WriteOutput($"Invalid condition: {error}", MessageSeverity.Error);
                return (int)CommandResult.Error;
            }
            monitor.Evaluator.RunUntilCondition = condition;
            return (int)CommandResult.Continue;
        });
        return command;
    }

    private static Command BuildGoCommand(MonitorBase monitor)
    {
        var addressArg = new Argument<string>("address")
        {
            Description = "Optional address (hex) to start executing code at.",
            Arity = ArgumentArity.ZeroOrOne
        }
        .MustBe16BitHex();

        var command = new Command("g", "Change the PC (Program Counter) to the specified address continue execution.")
        {
            addressArg,
        };

        command.SetAction(result =>
        {
            var address = result.GetValue(addressArg)!;
            if (string.IsNullOrEmpty(address))
                return (int)CommandResult.Continue;

            monitor.Cpu.PC = ushort.Parse(address, NumberStyles.AllowHexSpecifier, null);
            //monitor.WriteOutput($"Starting executing code at {monitor.Cpu.PC.ToHex("", lowerCase: true)}");

            return (int)CommandResult.Continue;

        });
        return command;
    }

    private static Command BuildSingleStepCommand(MonitorBase monitor)
    {
        var insCountArg = new Argument<ulong>("inscount")
        {
            DefaultValueFactory = _ => 1,
            Description = "Number of instructions to execute. Defaults to 1.",
            Arity = ArgumentArity.ZeroOrOne,
        };

        var command = new Command("z", "Single step through instructions. Optionally execute a specified number of instructions.")
        {
            insCountArg
        };

        command.SetAction(result =>
        {
            var inscount = result.GetValue(insCountArg)!;
            //monitor.WriteOutput($"Executing code at {monitor.Cpu.PC.ToHex("",lowerCase:true)} for {inscount.Value} instruction(s).");
            monitor.Cpu.Execute(monitor.Mem, LegacyExecEvaluator.InstructionCountExecEvaluator(inscount));
            // Last instruction
            // monitor.WriteOutput($"{OutputGen.GetLastInstructionDisassembly(monitor.Cpu, monitor.Mem)}");
            // Next instruction
            monitor.WriteOutput($"{OutputGen.GetNextInstructionDisassembly(monitor.Cpu, monitor.Mem)}");

            return (int)CommandResult.Ok;

        });
        return command;
    }

}
