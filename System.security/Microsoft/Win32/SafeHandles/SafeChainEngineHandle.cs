using System;

namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeChainEngineHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	public static readonly SafeChainEngineHandle MachineChainEngine = new SafeChainEngineHandle(1);

	public static readonly SafeChainEngineHandle UserChainEngine = new SafeChainEngineHandle(0);

	public SafeChainEngineHandle()
		: base(ownsHandle: true)
	{
	}

	private SafeChainEngineHandle(nint handle)
		: base(ownsHandle: true)
	{
		SetHandle(handle);
	}

	protected sealed override bool ReleaseHandle()
	{
		Interop.Crypt32.CertFreeCertificateChainEngine(handle);
		SetHandle(IntPtr.Zero);
		return true;
	}

	protected override void Dispose(bool disposing)
	{
		if (this != UserChainEngine && this != MachineChainEngine)
		{
			base.Dispose(disposing);
		}
	}
}
