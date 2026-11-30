using System;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ReactiveUI.Reactive;

namespace Highbyte.DotNet6502.App.Avalonia.Core;

/// <summary>
/// Helper for creating ReactiveCommands with automatic exception handling for WebAssembly.
/// In WASM, ReactiveCommand's internal exception handling uses threading which fails.
/// This wrapper catches exceptions and dispatches them to the UI thread handler.
/// </summary>
public static class ReactiveCommandHelper
{
    // --- Synchronous (non-async) overloads ---

    /// <summary>
    /// Creates a ReactiveCommand with automatic exception handling for WebAssembly.
    /// This overload accepts a synchronous action.
    /// </summary>
    public static ReactiveCommand<Unit, Unit> CreateSafeCommand(
        Action execute,
        IObservable<bool>? canExecute = null,
        IScheduler? outputScheduler = null,
        ILogger? logger = null)
    {
        if (!PlatformDetection.IsRunningInWebAssembly())
        {
            return ReactiveCommand.Create(execute, canExecute, outputScheduler);
        }

        // Use CreateFromTask in WASM to ensure proper execution on first click
        return ReactiveCommand.CreateFromTask(() =>
        {
            try
            {
                execute();
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Exception in command handler");
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() => throw ex);
            }
            return Task.CompletedTask;
        }, canExecute, outputScheduler);
    }

    /// <summary>
    /// Creates a ReactiveCommand with parameter and automatic exception handling for WebAssembly.
    /// This overload accepts a synchronous action.
    /// </summary>
    public static ReactiveCommand<TParam, Unit> CreateSafeCommand<TParam>(
        Action<TParam> execute,
        IObservable<bool>? canExecute = null,
        IScheduler? outputScheduler = null,
        ILogger? logger = null)
    {
        if (!PlatformDetection.IsRunningInWebAssembly())
        {
            return ReactiveCommand.Create(execute, canExecute, outputScheduler);
        }

        // Use CreateFromTask in WASM to ensure proper execution on first click
        return ReactiveCommand.CreateFromTask<TParam>((param) =>
        {
            try
            {
                execute(param);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Exception in command handler");
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() => throw ex);
            }
            return Task.CompletedTask;
        }, canExecute, outputScheduler);
    }

    /// <summary>
    /// Creates a ReactiveCommand with result and automatic exception handling for WebAssembly.
    /// This overload accepts a synchronous function.
    /// </summary>
    public static ReactiveCommand<Unit, TResult> CreateSafeCommandWithResult<TResult>(
        Func<TResult> execute,
        IObservable<bool>? canExecute = null,
        IScheduler? outputScheduler = null,
        ILogger? logger = null)
    {
        if (!PlatformDetection.IsRunningInWebAssembly())
        {
            return ReactiveCommand.Create(execute, canExecute, outputScheduler);
        }

        return ReactiveCommand.Create(() =>
        {
            try
            {
                return execute();
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Exception in command handler");
                // Call the exception handler directly instead of re-throwing to avoid unobserved task exceptions
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() => 
                    App.WasmExceptionHandler?.Invoke(ex));
                return default!;
            }
        }, canExecute, outputScheduler);
    }

    /// <summary>
    /// Creates a ReactiveCommand with parameter and result and automatic exception handling for WebAssembly.
    /// This overload accepts a synchronous function.
    /// </summary>
    public static ReactiveCommand<TParam, TResult> CreateSafeCommandWithResult<TParam, TResult>(
        Func<TParam, TResult> execute,
        IObservable<bool>? canExecute = null,
        IScheduler? outputScheduler = null,
        ILogger? logger = null)
    {
        if (!PlatformDetection.IsRunningInWebAssembly())
        {
            return ReactiveCommand.Create(execute, canExecute, outputScheduler);
        }

        return ReactiveCommand.Create<TParam, TResult>((param) =>
        {
            try
            {
                return execute(param);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Exception in command handler");
                // Call the exception handler directly instead of re-throwing to avoid unobserved task exceptions
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() => 
                    App.WasmExceptionHandler?.Invoke(ex));
                return default!;
            }
        }, canExecute, outputScheduler);
    }

    // --- Async overloads ---

    /// <summary>
    /// Creates a ReactiveCommand with automatic exception handling for WebAssembly.
    /// </summary>
    public static ReactiveCommand<Unit, Unit> CreateSafeCommand(
        Func<Task> execute,
        IObservable<bool>? canExecute = null,
        IScheduler? outputScheduler = null,
        ILogger? logger = null)
    {
        if (!PlatformDetection.IsRunningInWebAssembly())
        {
            return ReactiveCommand.CreateFromTask(execute, canExecute, outputScheduler);
        }

        return ReactiveCommand.CreateFromTask(async () =>
        {
            try
            {
                await execute();
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Exception in command handler");
                // Call the exception handler directly instead of re-throwing to avoid unobserved task exceptions
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() => 
                    App.WasmExceptionHandler?.Invoke(ex));
            }
        }, canExecute, outputScheduler);
    }

    /// <summary>
    /// Creates a ReactiveCommand with parameter and automatic exception handling for WebAssembly.
    /// </summary>
    public static ReactiveCommand<TParam, Unit> CreateSafeCommand<TParam>(
        Func<TParam, Task> execute,
        IObservable<bool>? canExecute = null,
        IScheduler? outputScheduler = null,
        ILogger? logger = null)
    {
        if (!PlatformDetection.IsRunningInWebAssembly())
        {
            return ReactiveCommand.CreateFromTask(execute, canExecute, outputScheduler);
        }

        return ReactiveCommand.CreateFromTask<TParam>(async (param) =>
        {
            try
            {
                await execute(param);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Exception in command handler");
                // Call the exception handler directly instead of re-throwing to avoid unobserved task exceptions
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() => 
                    App.WasmExceptionHandler?.Invoke(ex));
            }
        }, canExecute, outputScheduler);
    }

    /// <summary>
    /// Creates a ReactiveCommand with result and automatic exception handling for WebAssembly.
    /// </summary>
    public static ReactiveCommand<Unit, TResult> CreateSafeCommandWithResult<TResult>(
        Func<Task<TResult>> execute,
        IObservable<bool>? canExecute = null,
        IScheduler? outputScheduler = null,
        ILogger? logger = null)
    {
        if (!PlatformDetection.IsRunningInWebAssembly())
        {
            return ReactiveCommand.CreateFromTask(execute, canExecute, outputScheduler);
        }

        return ReactiveCommand.CreateFromTask(async () =>
        {
            try
            {
                return await execute();
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Exception in command handler");
                // Call the exception handler directly instead of re-throwing to avoid unobserved task exceptions
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() => 
                    App.WasmExceptionHandler?.Invoke(ex));
                return default!;
            }
        }, canExecute, outputScheduler);
    }

    /// <summary>
    /// Creates a ReactiveCommand with parameter and result and automatic exception handling for WebAssembly.
    /// </summary>
    public static ReactiveCommand<TParam, TResult> CreateSafeCommandWithResult<TParam, TResult>(
        Func<TParam, Task<TResult>> execute,
        IObservable<bool>? canExecute = null,
        IScheduler? outputScheduler = null,
        ILogger? logger = null)
    {
        if (!PlatformDetection.IsRunningInWebAssembly())
        {
            return ReactiveCommand.CreateFromTask(execute, canExecute, outputScheduler);
        }

        return ReactiveCommand.CreateFromTask<TParam, TResult>(async (param) =>
        {
            try
            {
                return await execute(param);
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Exception in command handler");
                // Call the exception handler directly instead of re-throwing to avoid unobserved task exceptions
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() => 
                    App.WasmExceptionHandler?.Invoke(ex));
                return default!;
            }
        }, canExecute, outputScheduler);
    }
}
