using System.Runtime.Versioning;

namespace Microsoft.Win32.SafeHandles;

public sealed class SafeNCryptProviderHandle : SafeNCryptHandle
{
	[SupportedOSPlatform("windows")]
	public SafeNCryptProviderHandle()
	{
	}

	internal SafeNCryptProviderHandle Duplicate()
	{
		return Duplicate<SafeNCryptProviderHandle>();
	}

	protected override bool ReleaseNativeHandle()
	{
		return ReleaseNativeWithNCryptFreeObject();
	}
}
