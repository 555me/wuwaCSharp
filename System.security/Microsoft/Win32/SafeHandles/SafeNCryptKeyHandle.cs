using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Microsoft.Win32.SafeHandles;

public sealed class SafeNCryptKeyHandle : SafeNCryptHandle
{
	[SupportedOSPlatform("windows")]
	public SafeNCryptKeyHandle()
	{
	}

	[SupportedOSPlatform("windows")]
	public SafeNCryptKeyHandle(nint handle, SafeHandle parentHandle)
		: base(handle, parentHandle)
	{
	}

	internal SafeNCryptKeyHandle Duplicate()
	{
		return Duplicate<SafeNCryptKeyHandle>();
	}

	protected override bool ReleaseNativeHandle()
	{
		return ReleaseNativeWithNCryptFreeObject();
	}
}
