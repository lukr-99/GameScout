using System.Runtime.ExceptionServices;

namespace GameScout.App.Tests;

/// <summary>Runs WPF code on its own STA thread and rethrows what it throws.</summary>
internal static class WpfThreadRunner
{
    public static T Run<T>(Func<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        T? result = default;
        Exception? captured = null;
        var thread = new Thread(() =>
        {
            try
            {
                result = action();
            }
            catch (Exception ex)
            {
                captured = ex;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (captured is not null)
            ExceptionDispatchInfo.Capture(captured).Throw();

        return result!;
    }
}
