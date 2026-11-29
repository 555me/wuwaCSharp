using System.Diagnostics.CodeAnalysis;
using System.IO;
using Microsoft.Win32.SafeHandles;

namespace System.Threading;

public sealed class Mutex : WaitHandle
{
	public Mutex(bool initiallyOwned, string? name, out bool createdNew)
	{
		CreateMutexCore(initiallyOwned, name, out createdNew);
	}

	public Mutex(bool initiallyOwned, string? name)
	{
		CreateMutexCore(initiallyOwned, name, out var _);
	}

	public Mutex(bool initiallyOwned)
	{
		CreateMutexCore(initiallyOwned, null, out var _);
	}

	public Mutex()
	{
		CreateMutexCore(initiallyOwned: false, null, out var _);
	}

	private Mutex(SafeWaitHandle handle)
	{
		SafeWaitHandle = handle;
	}

	public static Mutex OpenExisting(string name)
	{
		Mutex result;
		return OpenExistingWorker(name, out result) switch
		{
			OpenExistingResult.NameNotFound => throw new WaitHandleCannotBeOpenedException(), 
			OpenExistingResult.NameInvalid => throw new WaitHandleCannotBeOpenedException(SR.Format(SR.Threading_WaitHandleCannotBeOpenedException_InvalidHandle, name)), 
			OpenExistingResult.PathNotFound => throw new DirectoryNotFoundException(SR.Format(SR.IO_PathNotFound_Path, name)), 
			_ => result, 
		};
	}

	public static bool TryOpenExisting(string name, [NotNullWhen(true)] out Mutex? result)
	{
		return OpenExistingWorker(name, out result) == OpenExistingResult.Success;
	}

	private void CreateMutexCore(bool initiallyOwned, string name, out bool createdNew)
	{
		if (name != null)
		{
			SafeWaitHandle safeWaitHandle = WaitSubsystem.CreateNamedMutex(initiallyOwned, name, out createdNew);
			if (safeWaitHandle == null)
			{
				throw new WaitHandleCannotBeOpenedException(SR.Format(SR.Threading_WaitHandleCannotBeOpenedException_InvalidHandle, name));
			}
			SafeWaitHandle = safeWaitHandle;
		}
		else
		{
			SafeWaitHandle = WaitSubsystem.NewMutex(initiallyOwned);
			createdNew = true;
		}
	}

	private static OpenExistingResult OpenExistingWorker(string name, out Mutex result)
	{
		ArgumentException.ThrowIfNullOrEmpty(name, "name");
		OpenExistingResult openExistingResult = WaitSubsystem.OpenNamedMutex(name, out var result2);
		result = ((openExistingResult == OpenExistingResult.Success) ? new Mutex(result2) : null);
		return openExistingResult;
	}

	public void ReleaseMutex()
	{
		SafeWaitHandle safeWaitHandle = SafeWaitHandle;
		if (safeWaitHandle.IsInvalid)
		{
			WaitHandle.ThrowInvalidHandleException();
		}
		safeWaitHandle.DangerousAddRef();
		try
		{
			WaitSubsystem.ReleaseMutex(safeWaitHandle.DangerousGetHandle());
		}
		finally
		{
			safeWaitHandle.DangerousRelease();
		}
	}
}
