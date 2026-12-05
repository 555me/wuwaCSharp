using System;

namespace Cysharp.Threading.Tasks;

public static class UniTaskScheduler
{
	public static bool PropagateOperationCanceledException;

	public static event Action<Exception> UnobservedTaskException;

	internal static void PublishUnobservedTaskException(Exception ex)
	{
		if (ex != null && (PropagateOperationCanceledException || !(ex is OperationCanceledException)))
		{
			if (UnobservedTaskException != null)
			{
				UnobservedTaskException(ex);
			}
			else
			{
				Console.WriteLine("UnobservedTaskException: " + ex.ToString());
			}
		}
	}
}
