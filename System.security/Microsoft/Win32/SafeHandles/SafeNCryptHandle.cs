using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Microsoft.Win32.SafeHandles;

public abstract class SafeNCryptHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	[SupportedOSPlatform("windows")]
	protected SafeNCryptHandle()
		: base(ownsHandle: false)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	protected SafeNCryptHandle(nint handle, SafeHandle parentHandle)
		: base(ownsHandle: false)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}

	protected abstract bool ReleaseNativeHandle();
}
