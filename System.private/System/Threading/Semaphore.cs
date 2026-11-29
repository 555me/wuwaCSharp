using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace System.Threading;

public sealed class Semaphore : WaitHandle
{
	public Semaphore(int initialCount, int maximumCount)
		: this(initialCount, maximumCount, null)
	{
	}

	public Semaphore(int initialCount, int maximumCount, string? name)
		: this(initialCount, maximumCount, name, out var _)
	{
	}

	public Semaphore(int initialCount, int maximumCount, string? name, out bool createdNew)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(initialCount, "initialCount");
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maximumCount, "maximumCount");
		if (initialCount > maximumCount)
		{
			throw new ArgumentException(SR.Argument_SemaphoreInitialMaximum);
		}
		CreateSemaphoreCore(initialCount, maximumCount, name, out createdNew);
	}

	[SupportedOSPlatform("windows")]
	public static Semaphore OpenExisting(string name)
	{
		Semaphore result;
		return OpenExistingWorker(name, out result) switch
		{
			OpenExistingResult.NameNotFound => throw new WaitHandleCannotBeOpenedException(), 
			OpenExistingResult.NameInvalid => throw new WaitHandleCannotBeOpenedException(SR.Format(SR.Threading_WaitHandleCannotBeOpenedException_InvalidHandle, name)), 
			OpenExistingResult.PathNotFound => throw new IOException(SR.Format(SR.IO_PathNotFound_Path, name)), 
			_ => result, 
		};
	}

	[SupportedOSPlatform("windows")]
	public static bool TryOpenExisting(string name, [NotNullWhen(true)] out Semaphore? result)
	{
		return OpenExistingWorker(name, out result) == OpenExistingResult.Success;
	}

	public int Release()
	{
		return ReleaseCore(1);
	}

	public int Release(int releaseCount)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(releaseCount, "releaseCount");
		return ReleaseCore(releaseCount);
	}

	private void CreateSemaphoreCore(int initialCount, int maximumCount, string name, out bool createdNew)
	{
		if (name != null)
		{
			throw new PlatformNotSupportedException(SR.PlatformNotSupported_NamedSynchronizationPrimitives);
		}
		SafeWaitHandle = WaitSubsystem.NewSemaphore(initialCount, maximumCount);
		createdNew = true;
	}

	private static OpenExistingResult OpenExistingWorker(string name, out Semaphore result)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_NamedSynchronizationPrimitives);
	}

	private int ReleaseCore(int releaseCount)
	{
		SafeWaitHandle safeWaitHandle = SafeWaitHandle;
		if (safeWaitHandle.IsInvalid)
		{
			WaitHandle.ThrowInvalidHandleException();
		}
		safeWaitHandle.DangerousAddRef();
		try
		{
			return WaitSubsystem.ReleaseSemaphore(safeWaitHandle.DangerousGetHandle(), releaseCount);
		}
		finally
		{
			safeWaitHandle.DangerousRelease();
		}
	}
}
