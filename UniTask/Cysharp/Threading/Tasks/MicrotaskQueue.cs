using System;
using System.Threading;

namespace Cysharp.Threading.Tasks;

public static class MicrotaskQueue
{
	internal static readonly Action<object> EnqueueDelegate = (object state) =>
	{
		Enqueue((Action)state);
	};

	private const int InitialSize = 64;

	private static SpinLock gate = new SpinLock(enableThreadOwnerTracking: false);

	private static Action[] incoming = new Action[64];

	private static int incomingCount;

	private static Action[] processing = new Action[64];

	private static bool draining;

	public static void Enqueue(Action continuation)
	{
		bool lockTaken = false;
		try
		{
			gate.Enter(ref lockTaken);
			if (incomingCount == incoming.Length)
			{
				Array.Resize(ref incoming, incoming.Length * 2);
			}
			incoming[incomingCount++] = continuation;
		}
		finally
		{
			if (lockTaken)
			{
				gate.Exit(useMemoryBarrier: false);
			}
		}
	}

	public static void Drain()
	{
		if (draining)
		{
			return;
		}
		draining = true;
		try
		{
			while (true)
			{
				bool lockTaken = false;
				int num;
				Action[] array;
				try
				{
					gate.Enter(ref lockTaken);
					num = incomingCount;
					if (num == 0)
					{
						break;
					}
					array = incoming;
					incoming = processing;
					incomingCount = 0;
				}
				finally
				{
					if (lockTaken)
					{
						gate.Exit(useMemoryBarrier: false);
					}
				}
				processing = array;
				for (int i = 0; i < num; i++)
				{
					Action action = array[i];
					array[i] = null;
					try
					{
						action();
					}
					catch (Exception ex)
					{
						UniTaskScheduler.PublishUnobservedTaskException(ex);
					}
				}
			}
		}
		finally
		{
			draining = false;
		}
	}

	public static int Clear()
	{
		bool lockTaken = false;
		try
		{
			gate.Enter(ref lockTaken);
			int num = incomingCount;
			Array.Clear(incoming, 0, num);
			incomingCount = 0;
			return num;
		}
		finally
		{
			if (lockTaken)
			{
				gate.Exit(useMemoryBarrier: false);
			}
		}
	}
}
