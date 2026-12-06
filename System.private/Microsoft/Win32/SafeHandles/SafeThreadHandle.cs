using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeThreadHandle : SafeHandle
{
	public override bool IsInvalid
	{
		get
		{
			long num = handle;
			if ((ulong)(num - -1) <= 1uL)
			{
				return true;
			}
			return false;
		}
	}

	public SafeThreadHandle()
		: base(0, ownsHandle: true)
	{
	}

	protected override bool ReleaseHandle()
	{
		return Interop.Kernel32.CloseHandle(handle);
	}
}
