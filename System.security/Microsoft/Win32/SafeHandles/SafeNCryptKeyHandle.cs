using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Microsoft.Win32.SafeHandles;

public sealed class SafeNCryptKeyHandle : SafeNCryptHandle
{
	[SupportedOSPlatform("windows")]
	public SafeNCryptKeyHandle()
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	[SupportedOSPlatform("windows")]
	public SafeNCryptKeyHandle(nint handle, SafeHandle parentHandle)
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	protected override bool ReleaseNativeHandle()
	{
		return false;
	}
}
