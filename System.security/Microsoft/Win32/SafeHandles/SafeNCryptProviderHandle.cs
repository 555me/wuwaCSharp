using System;
using System.Runtime.Versioning;

namespace Microsoft.Win32.SafeHandles;

public sealed class SafeNCryptProviderHandle : SafeNCryptHandle
{
	[SupportedOSPlatform("windows")]
	public SafeNCryptProviderHandle()
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	protected override bool ReleaseNativeHandle()
	{
		return false;
	}
}
