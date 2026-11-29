using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace System.Threading;

public class EventWaitHandle : WaitHandle
{
	public EventWaitHandle(bool initialState, EventResetMode mode)
		: this(initialState, mode, null, out var _)
	{
	}

	public EventWaitHandle(bool initialState, EventResetMode mode, string? name)
		: this(initialState, mode, name, out var _)
	{
	}

	public EventWaitHandle(bool initialState, EventResetMode mode, string? name, out bool createdNew)
	{
		if (mode != EventResetMode.AutoReset && mode != EventResetMode.ManualReset)
		{
			throw new ArgumentException(SR.Argument_InvalidFlag, "mode");
		}
		CreateEventCore(initialState, mode, name, out createdNew);
	}

	[SupportedOSPlatform("windows")]
	public static EventWaitHandle OpenExisting(string name)
	{
		EventWaitHandle result;
		return OpenExistingWorker(name, out result) switch
		{
			OpenExistingResult.NameNotFound => throw new WaitHandleCannotBeOpenedException(), 
			OpenExistingResult.NameInvalid => throw new WaitHandleCannotBeOpenedException(SR.Format(SR.Threading_WaitHandleCannotBeOpenedException_InvalidHandle, name)), 
			OpenExistingResult.PathNotFound => throw new DirectoryNotFoundException(SR.Format(SR.IO_PathNotFound_Path, name)), 
			_ => result, 
		};
	}

	[SupportedOSPlatform("windows")]
	public static bool TryOpenExisting(string name, [NotNullWhen(true)] out EventWaitHandle? result)
	{
		return OpenExistingWorker(name, out result) == OpenExistingResult.Success;
	}

	private void CreateEventCore(bool initialState, EventResetMode mode, string name, out bool createdNew)
	{
		if (name != null)
		{
			throw new PlatformNotSupportedException(SR.PlatformNotSupported_NamedSynchronizationPrimitives);
		}
		SafeWaitHandle = WaitSubsystem.NewEvent(initialState, mode);
		createdNew = true;
	}

	private static OpenExistingResult OpenExistingWorker(string name, out EventWaitHandle result)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_NamedSynchronizationPrimitives);
	}

	public bool Reset()
	{
		SafeWaitHandle safeWaitHandle = ValidateHandle();
		try
		{
			WaitSubsystem.ResetEvent(safeWaitHandle.DangerousGetHandle());
			return true;
		}
		finally
		{
			safeWaitHandle.DangerousRelease();
		}
	}

	public bool Set()
	{
		SafeWaitHandle safeWaitHandle = ValidateHandle();
		try
		{
			WaitSubsystem.SetEvent(safeWaitHandle.DangerousGetHandle());
			return true;
		}
		finally
		{
			safeWaitHandle.DangerousRelease();
		}
	}

	internal static bool Set(SafeWaitHandle waitHandle)
	{
		waitHandle.DangerousAddRef();
		try
		{
			WaitSubsystem.SetEvent(waitHandle.DangerousGetHandle());
			return true;
		}
		finally
		{
			waitHandle.DangerousRelease();
		}
	}

	private SafeWaitHandle ValidateHandle()
	{
		SafeWaitHandle safeWaitHandle = SafeWaitHandle;
		if (safeWaitHandle.IsInvalid)
		{
			WaitHandle.ThrowInvalidHandleException();
		}
		safeWaitHandle.DangerousAddRef();
		return safeWaitHandle;
	}
}
