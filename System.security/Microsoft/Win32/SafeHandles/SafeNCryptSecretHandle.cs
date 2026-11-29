using System;
using System.Runtime.Versioning;

namespace Microsoft.Win32.SafeHandles;

public sealed class SafeNCryptSecretHandle : SafeNCryptHandle
{
	[SupportedOSPlatform("windows")]
	public SafeNCryptSecretHandle()
	{
		throw new PlatformNotSupportedException(SR.PlatformNotSupported_CryptographyCng);
	}

	protected override bool ReleaseNativeHandle()
	{
		return false;
	}
}
